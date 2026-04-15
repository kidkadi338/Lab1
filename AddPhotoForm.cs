using System;
using System.Windows.Forms;

namespace PhotoManager
{
    public class AddPhotoForm : Form
    {
        public string Description { get; private set; }
        public DateTime DateTaken { get; private set; }

        private TextBox descriptionTextBox;
        private DateTimePicker datePicker;
        private Button okButton;
        private Button cancelButton;

        public AddPhotoForm()
        {
            this.Text = "Добавить описание";
            this.Width = 360;
            this.Height = 185;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var descLabel = new Label
            { Text = "Описание:", Left = 10, Top = 18, Width = 80 };
            descriptionTextBox = new TextBox
            { Left = 100, Top = 15, Width = 230 };

            var dateLabel = new Label
            { Text = "Дата съёмки:", Left = 10, Top = 55, Width = 85 };
            datePicker = new DateTimePicker
            {
                Left = 100,
                Top = 52,
                Width = 230,
                Format = DateTimePickerFormat.Short
            };

            okButton = new Button
            { Text = "OK", Left = 100, Top = 100, Width = 100 };
            okButton.Click += (s, e) =>
            {
                Description = descriptionTextBox.Text;
                DateTaken = datePicker.Value;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            cancelButton = new Button
            { Text = "Отмена", Left = 215, Top = 100, Width = 100 };
            cancelButton.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
       descLabel, descriptionTextBox,
       dateLabel, datePicker,
       okButton, cancelButton
            });
        }
    }
}