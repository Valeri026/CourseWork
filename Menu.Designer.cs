namespace WordChains
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxDifficulty = new System.Windows.Forms.GroupBox();
            this.radioHard = new System.Windows.Forms.RadioButton();
            this.radioMadium = new System.Windows.Forms.RadioButton();
            this.radioEasy = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.comboWordLength = new System.Windows.Forms.ComboBox();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonRules = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.labelDictionaryInfo = new System.Windows.Forms.Label();
            this.groupBoxDifficulty.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Snap ITC", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(180, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(393, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "ЦЕПОЧКА СЛОВ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxDifficulty
            // 
            this.groupBoxDifficulty.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxDifficulty.Controls.Add(this.radioHard);
            this.groupBoxDifficulty.Controls.Add(this.radioMadium);
            this.groupBoxDifficulty.Controls.Add(this.radioEasy);
            this.groupBoxDifficulty.Font = new System.Drawing.Font("Ravie", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxDifficulty.ForeColor = System.Drawing.SystemColors.Desktop;
            this.groupBoxDifficulty.Location = new System.Drawing.Point(262, 175);
            this.groupBoxDifficulty.Name = "groupBoxDifficulty";
            this.groupBoxDifficulty.Size = new System.Drawing.Size(250, 120);
            this.groupBoxDifficulty.TabIndex = 1;
            this.groupBoxDifficulty.TabStop = false;
            this.groupBoxDifficulty.Text = "Уровень сложности";
            // 
            // radioHard
            // 
            this.radioHard.AutoSize = true;
            this.radioHard.ForeColor = System.Drawing.Color.BlueViolet;
            this.radioHard.Location = new System.Drawing.Point(27, 85);
            this.radioHard.Name = "radioHard";
            this.radioHard.Size = new System.Drawing.Size(105, 25);
            this.radioHard.TabIndex = 2;
            this.radioHard.Text = "Сложный";
            this.radioHard.UseVisualStyleBackColor = true;
            this.radioHard.CheckedChanged += new System.EventHandler(this.radioHard_CheckedChanged);
            // 
            // radioMadium
            // 
            this.radioMadium.AutoSize = true;
            this.radioMadium.ForeColor = System.Drawing.Color.Blue;
            this.radioMadium.Location = new System.Drawing.Point(27, 59);
            this.radioMadium.Name = "radioMadium";
            this.radioMadium.Size = new System.Drawing.Size(98, 25);
            this.radioMadium.TabIndex = 1;
            this.radioMadium.Text = "Средний";
            this.radioMadium.UseVisualStyleBackColor = true;
            this.radioMadium.CheckedChanged += new System.EventHandler(this.radioMadium_CheckedChanged);
            // 
            // radioEasy
            // 
            this.radioEasy.AutoSize = true;
            this.radioEasy.Checked = true;
            this.radioEasy.Font = new System.Drawing.Font("Ravie", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioEasy.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.radioEasy.Location = new System.Drawing.Point(27, 33);
            this.radioEasy.Name = "radioEasy";
            this.radioEasy.Size = new System.Drawing.Size(82, 23);
            this.radioEasy.TabIndex = 0;
            this.radioEasy.TabStop = true;
            this.radioEasy.Text = "Легкий";
            this.radioEasy.UseVisualStyleBackColor = true;
            this.radioEasy.CheckedChanged += new System.EventHandler(this.radioEasy_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Ravie", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(330, 313);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "Длина слова:";
            // 
            // comboWordLength
            // 
            this.comboWordLength.BackColor = System.Drawing.Color.Blue;
            this.comboWordLength.Font = new System.Drawing.Font("Broadway", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboWordLength.ForeColor = System.Drawing.SystemColors.Control;
            this.comboWordLength.FormattingEnabled = true;
            this.comboWordLength.Items.AddRange(new object[] {
            "3",
            "4"});
            this.comboWordLength.Location = new System.Drawing.Point(334, 349);
            this.comboWordLength.Name = "comboWordLength";
            this.comboWordLength.Size = new System.Drawing.Size(125, 25);
            this.comboWordLength.TabIndex = 3;
            this.comboWordLength.SelectedIndexChanged += new System.EventHandler(this.comboWordLength_SelectedIndexChanged);
            // 
            // buttonStart
            // 
            this.buttonStart.BackColor = System.Drawing.Color.Blue;
            this.buttonStart.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonStart.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonStart.Location = new System.Drawing.Point(251, 400);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(136, 33);
            this.buttonStart.TabIndex = 4;
            this.buttonStart.Text = "НАЧАТЬ ИГРУ";
            this.buttonStart.UseVisualStyleBackColor = false;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // buttonRules
            // 
            this.buttonRules.BackColor = System.Drawing.Color.Blue;
            this.buttonRules.Font = new System.Drawing.Font("Snap ITC", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRules.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonRules.Location = new System.Drawing.Point(261, 123);
            this.buttonRules.Name = "buttonRules";
            this.buttonRules.Size = new System.Drawing.Size(251, 31);
            this.buttonRules.TabIndex = 5;
            this.buttonRules.Text = "Правила игры";
            this.buttonRules.UseVisualStyleBackColor = false;
            this.buttonRules.Click += new System.EventHandler(this.buttonRules_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.buttonExit.Font = new System.Drawing.Font("Ravie", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.buttonExit.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonExit.Location = new System.Drawing.Point(443, 400);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(130, 33);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "ВЫХОД";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // labelDictionaryInfo
            // 
            this.labelDictionaryInfo.AutoSize = true;
            this.labelDictionaryInfo.BackColor = System.Drawing.Color.Transparent;
            this.labelDictionaryInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelDictionaryInfo.Font = new System.Drawing.Font("Broadway", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDictionaryInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.labelDictionaryInfo.Location = new System.Drawing.Point(504, 527);
            this.labelDictionaryInfo.Name = "labelDictionaryInfo";
            this.labelDictionaryInfo.Size = new System.Drawing.Size(147, 17);
            this.labelDictionaryInfo.TabIndex = 7;
            this.labelDictionaryInfo.Text = "Словарь: 150+ слов";
            this.labelDictionaryInfo.Click += new System.EventHandler(this.labelDictionaryInfo_Click);
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(732, 553);
            this.Controls.Add(this.labelDictionaryInfo);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonRules);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.comboWordLength);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBoxDifficulty);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "\"Цепочка слов\"";
            this.groupBoxDifficulty.ResumeLayout(false);
            this.groupBoxDifficulty.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxDifficulty;
        private System.Windows.Forms.RadioButton radioHard;
        private System.Windows.Forms.RadioButton radioMadium;
        private System.Windows.Forms.RadioButton radioEasy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboWordLength;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonRules;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Label labelDictionaryInfo;
    }
}

