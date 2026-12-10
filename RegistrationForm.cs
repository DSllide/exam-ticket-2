internal sealed class RegistrationForm : Form
{
    private readonly List<(string Name, int Age)> participants =
    [
        ("Олена", 19),
        ("Ігор", 16),
        ("Марія", 22)
    ];

    private readonly TextBox nameBox = new() { Location = new Point(16, 42), Width = 216, TabIndex = 0 };
    private readonly TextBox ageBox = new() { Location = new Point(244, 42), Width = 68, TabIndex = 1 };
    private readonly ListBox participantsList = new() { Location = new Point(16, 86), Size = new Size(420, 202), TabIndex = 3 };
    private readonly Label countLabel = new() { Location = new Point(16, 303), AutoSize = true };

    public RegistrationForm()
    {
        Text = "Реєстрація учасників";
        ClientSize = new Size(452, 340);
        Font = new Font("Segoe UI", 10);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var nameLabel = new Label { Text = "Ім’я", Location = new Point(16, 16), AutoSize = true };
        var ageLabel = new Label { Text = "Вік", Location = new Point(244, 16), AutoSize = true };
        var addButton = new Button
        {
            Text = "Додати",
            Location = new Point(324, 39),
            Size = new Size(112, 31),
            TabIndex = 2
        };

        addButton.Click += AddParticipant;
        AcceptButton = addButton;
        Controls.AddRange([nameLabel, ageLabel, nameBox, ageBox, addButton, participantsList, countLabel]);
        RefreshParticipants();
    }

    private void AddParticipant(object? sender, EventArgs e)
    {
        string name = nameBox.Text.Trim();
        if (name.Length == 0)
        {
            ShowError("Введіть ім’я учасника.", nameBox);
            return;
        }

        if (participants.Any(participant => string.Equals(participant.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("Учасник із таким ім’ям уже є у списку.", nameBox);
            return;
        }

        if (!int.TryParse(ageBox.Text, out int age) || age < 18)
        {
            ShowError("Вік має бути цілим числом від 18 років.", ageBox);
            return;
        }

        participants.Add((name, age));
        RefreshParticipants();
        nameBox.Clear();
        ageBox.Clear();
        nameBox.Focus();
    }

    private void RefreshParticipants()
    {
        participantsList.Items.Clear();
        foreach (var participant in participants)
            participantsList.Items.Add($"{participant.Name} — {participant.Age}");

        countLabel.Text = $"Кількість учасників: {participants.Count}";
    }

    private void ShowError(string message, TextBox input)
    {
        MessageBox.Show(this, message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        input.Focus();
        input.SelectAll();
    }
}
