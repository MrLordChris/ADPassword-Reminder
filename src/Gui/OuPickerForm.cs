using ADPasswordReminder.Core;

namespace ADPasswordReminder.Gui;

public class OuPickerForm : Form
{
    readonly CheckedListBox list = new() { Dock = DockStyle.Fill, CheckOnClick = true, HorizontalScrollbar = true };

    public List<string> Selected => list.CheckedItems.Cast<string>().ToList();

    public OuPickerForm(IEnumerable<string> available, IEnumerable<string> preselected)
    {
        Text = Localizer.T("ou.title");
        Width = 760;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 9f);

        var pre = new HashSet<string>(preselected, StringComparer.OrdinalIgnoreCase);
        foreach (var dn in available) list.Items.Add(dn, pre.Contains(dn));

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
        var cancel = new Button { Text = Localizer.T("btn.cancel"), DialogResult = DialogResult.Cancel, Width = 100 };
        var ok = new Button { Text = Localizer.T("btn.apply"), DialogResult = DialogResult.OK, Width = 100 };
        bottom.Controls.Add(cancel);
        bottom.Controls.Add(ok);

        Controls.Add(list);
        Controls.Add(bottom);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}
