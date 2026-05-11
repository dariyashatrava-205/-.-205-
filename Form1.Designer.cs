namespace BusStation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBusNumber = new TextBox();
            txtDeparture = new TextBox();
            txtDestination = new TextBox();
            txtTime = new TextBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnShow = new Button();
            listBoxFlights = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 0;
            label1.Text = "Номер автобуса";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(141, 9);
            label2.Name = "label2";
            label2.Size = new Size(117, 15);
            label2.TabIndex = 1;
            label2.Text = "Пункт відправлення";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(281, 9);
            label3.Name = "label3";
            label3.Size = new Size(115, 15);
            label3.TabIndex = 2;
            label3.Text = "Пункт призначення";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(426, 9);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 3;
            label4.Text = "Час відправлення";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(558, 9);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 4;
            label5.Text = "Вартість квитка";
            // 
            // txtBusNumber
            // 
            txtBusNumber.Location = new Point(11, 31);
            txtBusNumber.Name = "txtBusNumber";
            txtBusNumber.Size = new Size(97, 23);
            txtBusNumber.TabIndex = 5;
            // 
            // txtDeparture
            // 
            txtDeparture.Location = new Point(141, 31);
            txtDeparture.Name = "txtDeparture";
            txtDeparture.Size = new Size(117, 23);
            txtDeparture.TabIndex = 6;
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(281, 31);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(115, 23);
            txtDestination.TabIndex = 7;
            // 
            // txtTime
            // 
            txtTime.Location = new Point(426, 27);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(104, 23);
            txtTime.TabIndex = 8;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(558, 27);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(91, 23);
            txtPrice.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(11, 97);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(103, 23);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Додати рейс";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 126);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(109, 23);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Видалити рейс";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(12, 155);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(130, 23);
            btnShow.TabIndex = 11;
            btnShow.Text = "Перегляд всіх рейсів";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // listBoxFlights
            // 
            listBoxFlights.FormattingEnabled = true;
            listBoxFlights.Location = new Point(11, 210);
            listBoxFlights.Name = "listBoxFlights";
            listBoxFlights.Size = new Size(537, 184);
            listBoxFlights.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBoxFlights);
            Controls.Add(btnShow);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtPrice);
            Controls.Add(txtTime);
            Controls.Add(txtDestination);
            Controls.Add(txtDeparture);
            Controls.Add(txtBusNumber);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBusNumber;
        private TextBox txtDeparture;
        private TextBox txtDestination;
        private TextBox txtTime;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnShow;
        private ListBox listBoxFlights;
    }
}
