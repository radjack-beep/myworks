using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

internal sealed class CityChoice
{
    public string Name;
    public string ZoneId;
    public CityChoice(string name, string zoneId) { Name = name; ZoneId = zoneId; }
    public override string ToString() { return Name; }
}

internal sealed class ClockRow
{
    public CityChoice City;
    public Panel Card;
    public Label TimeLabel;
    public Label DateLabel;
}

internal sealed class WorldClockForm : Form
{
    private readonly List<ClockRow> rows = new List<ClockRow>();
    private readonly List<CityChoice> choices = new List<CityChoice>();
    private readonly FlowLayoutPanel list = new FlowLayoutPanel();
    private readonly ComboBox picker = new ComboBox();
    private readonly Button formatButton = new Button();
    private readonly Timer timer = new Timer();
    private bool use24Hour = true;

    public WorldClockForm()
    {
        Text = "世界时钟";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(600, 700);
        MinimumSize = new Size(500, 500);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10F);

        Label title = new Label();
        title.Text = "世界时钟";
        title.Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(28, 39, 56);
        title.Location = new Point(22, 17);
        title.AutoSize = true;
        Controls.Add(title);

        Label subtitle = new Label();
        subtitle.Text = "查看不同城市的当前时间";
        subtitle.ForeColor = Color.FromArgb(100, 112, 129);
        subtitle.Location = new Point(25, 62);
        subtitle.AutoSize = true;
        Controls.Add(subtitle);

        formatButton.Text = "切换 12/24 小时制";
        formatButton.Location = new Point(395, 27);
        formatButton.Size = new Size(155, 36);
        formatButton.FlatStyle = FlatStyle.Flat;
        formatButton.BackColor = Color.White;
        formatButton.Click += delegate { use24Hour = !use24Hour; UpdateClocks(); };
        Controls.Add(formatButton);

        choices.Add(new CityChoice("新加坡", "Singapore Standard Time"));
        choices.Add(new CityChoice("首尔", "Korea Standard Time"));
        choices.Add(new CityChoice("香港", "China Standard Time"));
        choices.Add(new CityChoice("台北", "Taipei Standard Time"));
        choices.Add(new CityChoice("迪拜", "Arabian Standard Time"));
        choices.Add(new CityChoice("巴黎", "Romance Standard Time"));
        choices.Add(new CityChoice("柏林", "W. Europe Standard Time"));
        choices.Add(new CityChoice("莫斯科", "Russian Standard Time"));
        choices.Add(new CityChoice("孟买", "India Standard Time"));
        choices.Add(new CityChoice("曼谷", "SE Asia Standard Time"));
        choices.Add(new CityChoice("奥克兰", "New Zealand Standard Time"));

        picker.DropDownStyle = ComboBoxStyle.DropDownList;
        picker.Location = new Point(25, 105);
        picker.Size = new Size(330, 32);
        picker.Items.AddRange(choices.ToArray());
        picker.SelectedIndex = 0;
        Controls.Add(picker);

        Button addButton = new Button();
        addButton.Text = "添加城市";
        addButton.Location = new Point(370, 102);
        addButton.Size = new Size(120, 36);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.BackColor = Color.FromArgb(46, 105, 220);
        addButton.ForeColor = Color.White;
        addButton.Click += AddSelectedCity;
        Controls.Add(addButton);

        list.Location = new Point(20, 155);
        list.Size = new Size(545, 485);
        list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        list.AutoScroll = true;
        list.FlowDirection = FlowDirection.TopDown;
        list.WrapContents = false;
        list.BackColor = BackColor;
        Controls.Add(list);

        AddCity(new CityChoice("本地时间", TimeZoneInfo.Local.Id));
        AddCity(new CityChoice("北京", "China Standard Time"));
        AddCity(new CityChoice("东京", "Tokyo Standard Time"));
        AddCity(new CityChoice("伦敦", "GMT Standard Time"));
        AddCity(new CityChoice("纽约", "Eastern Standard Time"));
        AddCity(new CityChoice("洛杉矶", "Pacific Standard Time"));
        AddCity(new CityChoice("悉尼", "AUS Eastern Standard Time"));

        timer.Interval = 1000;
        timer.Tick += delegate { UpdateClocks(); };
        timer.Start();
        UpdateClocks();
    }

    private void AddSelectedCity(object sender, EventArgs e)
    {
        CityChoice selected = picker.SelectedItem as CityChoice;
        if (selected == null) return;
        foreach (ClockRow row in rows) if (row.City.Name == selected.Name) return;
        AddCity(selected);
        UpdateClocks();
    }

    private void AddCity(CityChoice city)
    {
        TimeZoneInfo zone;
        try { zone = TimeZoneInfo.FindSystemTimeZoneById(city.ZoneId); }
        catch { return; }

        ClockRow row = new ClockRow();
        row.City = city;
        row.Card = new Panel();
        row.Card.Size = new Size(515, 82);
        row.Card.Margin = new Padding(3, 4, 3, 4);
        row.Card.BackColor = Color.White;

        Label name = new Label();
        name.Text = city.Name;
        name.Location = new Point(16, 10);
        name.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
        name.ForeColor = Color.FromArgb(45, 57, 75);
        name.AutoSize = true;
        row.Card.Controls.Add(name);

        row.TimeLabel = new Label();
        row.TimeLabel.Location = new Point(16, 39);
        row.TimeLabel.Font = new Font("Consolas", 18F);
        row.TimeLabel.ForeColor = Color.FromArgb(35, 91, 190);
        row.TimeLabel.AutoSize = true;
        row.Card.Controls.Add(row.TimeLabel);

        row.DateLabel = new Label();
        row.DateLabel.Location = new Point(300, 30);
        row.DateLabel.ForeColor = Color.FromArgb(100, 112, 129);
        row.DateLabel.AutoSize = true;
        row.Card.Controls.Add(row.DateLabel);

        if (city.Name != "本地时间")
        {
            Button remove = new Button();
            remove.Text = "移除";
            remove.Size = new Size(55, 28);
            remove.Location = new Point(445, 26);
            remove.FlatStyle = FlatStyle.Flat;
            remove.Click += delegate {
                list.Controls.Remove(row.Card);
                rows.Remove(row);
                row.Card.Dispose();
            };
            row.Card.Controls.Add(remove);
        }

        rows.Add(row);
        list.Controls.Add(row.Card);
    }

    private void UpdateClocks()
    {
        DateTime utc = DateTime.UtcNow;
        foreach (ClockRow row in rows)
        {
            try
            {
                TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(row.City.ZoneId);
                DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
                row.TimeLabel.Text = local.ToString(use24Hour ? "HH:mm:ss" : "hh:mm:ss tt");
                row.DateLabel.Text = local.ToString("yyyy年M月d日 dddd");
            }
            catch { }
        }
    }
}

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new WorldClockForm());
    }
}

