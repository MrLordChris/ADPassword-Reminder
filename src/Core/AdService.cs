using System.DirectoryServices;

namespace ADPasswordReminder.Core;

public record AdUser(
    string Sam,
    string DisplayName,
    string GivenName,
    string Surname,
    string? Mail,
    DateTime? Expiry,
    string? ManagerDn);

public class PasswordPolicy
{
    public int MinLength { get; set; }
    public int MaxAgeDays { get; set; }
    public int History { get; set; }
    public bool Complexity { get; set; }
}

/// <summary>
/// Reads users and policies from Active Directory. The expiry date comes from the computed attribute
/// msDS-UserPasswordExpiryTimeComputed and therefore also respects Fine-Grained Password Policies.
/// </summary>
public static class AdService
{
    const string Bit = "1.2.840.113556.1.4.803";      // LDAP_MATCHING_RULE_BIT_AND
    const string Chain = "1.2.840.113556.1.4.1941";   // LDAP_MATCHING_RULE_IN_CHAIN

    static readonly string[] UserProps =
    {
        "sAMAccountName", "displayName", "givenName", "sn", "mail",
        "pwdLastSet", "msDS-UserPasswordExpiryTimeComputed", "manager"
    };

    public static string GetDefaultNamingContext()
    {
        using var rootDse = new DirectoryEntry("LDAP://RootDSE");
        return (string)(rootDse.Properties["defaultNamingContext"].Value
                        ?? throw new InvalidOperationException(Localizer.T("err.domain")));
    }

    public static PasswordPolicy GetPolicy()
    {
        var dn = GetDefaultNamingContext();
        using var root = new DirectoryEntry("LDAP://" + dn);
        using var searcher = new DirectorySearcher(root, "(objectClass=domainDNS)",
            new[] { "minPwdLength", "maxPwdAge", "pwdHistoryLength", "pwdProperties" }, SearchScope.Base);
        var r = searcher.FindOne();
        var p = new PasswordPolicy();
        if (r == null) return p;

        p.MinLength = (int)ToLong(r, "minPwdLength");
        var maxAge = ToLong(r, "maxPwdAge"); // negative 100-ns ticks
        p.MaxAgeDays = (maxAge == 0 || maxAge == long.MinValue) ? 0 : (int)(-maxAge / TimeSpan.TicksPerDay);
        p.History = (int)ToLong(r, "pwdHistoryLength");
        p.Complexity = (ToLong(r, "pwdProperties") & 1) == 1;
        return p;
    }

    /// <summary>All enabled users whose password can expire (with or without email address).</summary>
    public static List<AdUser> GetUsers(AdSettings s)
    {
        var result = new Dictionary<string, AdUser>(StringComparer.OrdinalIgnoreCase);
        var bases = s.SearchBases.Where(b => !string.IsNullOrWhiteSpace(b)).ToList();
        if (bases.Count == 0) bases.Add(GetDefaultNamingContext());

        var filter =
            "(&(objectCategory=person)(objectClass=user)" +
            $"(!(userAccountControl:{Bit}:=2))" +        // not disabled
            $"(!(userAccountControl:{Bit}:=65536))";     // password can expire
        if (!string.IsNullOrWhiteSpace(s.IncludeGroupDn))
            filter += $"(memberOf:{Chain}:={Escape(s.IncludeGroupDn)})";
        if (!string.IsNullOrWhiteSpace(s.ExcludeGroupDn))
            filter += $"(!(memberOf:{Chain}:={Escape(s.ExcludeGroupDn)}))";
        filter += ")";

        foreach (var b in bases)
        {
            using var entry = new DirectoryEntry("LDAP://" + b);
            using var searcher = new DirectorySearcher(entry, filter, UserProps, SearchScope.Subtree) { PageSize = 500 };
            using var found = searcher.FindAll();
            foreach (SearchResult r in found)
            {
                var u = ToUser(r);
                if (u != null) result[u.Sam] = u;
            }
        }
        return result.Values.ToList();
    }

    public static AdUser? GetUserBySam(string sam)
    {
        var root = GetDefaultNamingContext();
        using var entry = new DirectoryEntry("LDAP://" + root);
        using var searcher = new DirectorySearcher(entry,
            $"(&(objectCategory=person)(objectClass=user)(sAMAccountName={Escape(sam)}))", UserProps, SearchScope.Subtree);
        var r = searcher.FindOne();
        return r == null ? null : ToUser(r);
    }

    public static string? GetMail(string dn)
    {
        try
        {
            using var e = new DirectoryEntry("LDAP://" + dn);
            return e.Properties["mail"].Value as string;
        }
        catch { return null; }
    }

    /// <summary>Domain root and all OUs (for the picker in the GUI).</summary>
    public static List<string> ListOus()
    {
        var root = GetDefaultNamingContext();
        var list = new List<string> { root };
        using var entry = new DirectoryEntry("LDAP://" + root);
        using var searcher = new DirectorySearcher(entry, "(objectClass=organizationalUnit)",
            new[] { "distinguishedName" }, SearchScope.Subtree) { PageSize = 500 };
        using var found = searcher.FindAll();
        foreach (SearchResult r in found)
            if (r.Properties["distinguishedName"].Count > 0)
                list.Add((string)r.Properties["distinguishedName"][0]!);
        return list.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    }

    static AdUser? ToUser(SearchResult r)
    {
        var sam = Str(r, "sAMAccountName");
        if (string.IsNullOrEmpty(sam)) return null;

        DateTime? expiry = null;
        var pwdLastSet = ToLong(r, "pwdLastSet");
        var computed = ToLong(r, "msDS-UserPasswordExpiryTimeComputed");
        if (pwdLastSet > 0 && computed > 0 && computed != long.MaxValue)
        {
            try { expiry = DateTime.FromFileTimeUtc(computed).ToLocalTime(); } catch { expiry = null; }
        }

        var display = Str(r, "displayName");
        var mail = Str(r, "mail");
        var manager = Str(r, "manager");
        return new AdUser(
            sam,
            string.IsNullOrWhiteSpace(display) ? sam : display,
            Str(r, "givenName"),
            Str(r, "sn"),
            string.IsNullOrWhiteSpace(mail) ? null : mail,
            expiry,
            string.IsNullOrWhiteSpace(manager) ? null : manager);
    }

    static string Str(SearchResult r, string name) =>
        r.Properties[name].Count > 0 ? r.Properties[name][0]?.ToString() ?? "" : "";

    static long ToLong(SearchResult r, string name) =>
        r.Properties[name].Count > 0 ? Convert.ToInt64(r.Properties[name][0]) : 0;

    static string Escape(string v) => v
        .Replace("\\", "\\5c").Replace("*", "\\2a")
        .Replace("(", "\\28").Replace(")", "\\29").Replace("\0", "\\00");
}
