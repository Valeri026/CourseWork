namespace WordChains
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameForm));
            this.labelTarget = new System.Windows.Forms.Label();
            this.labelSteps = new System.Windows.Forms.Label();
            this.listBoxChain = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelCurrentWord = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxNewWord = new System.Windows.Forms.TextBox();
            this.buttonMakeStep = new System.Windows.Forms.Button();
            this.buttonHint = new System.Windows.Forms.Button();
            this.buttonRestart = new System.Windows.Forms.Button();
            this.buttonMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTarget
            // 
            this.labelTarget.AutoSize = true;
            this.labelTarget.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.labelTarget.Font = new System.Drawing.Font("Broadway", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTarget.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelTarget.Location = new System.Drawing.Point(462, 94);
            this.labelTarget.Name = "labelTarget";
            this.labelTarget.Size = new System.Drawing.Size(112, 22);
            this.labelTarget.TabIndex = 0;
            this.labelTarget.Text = "КОТ -> ПЕС";
            // 
            // labelSteps
            // 
            this.labelSteps.AutoSize = true;
            this.labelSteps.BackColor = System.Drawing.Color.BlueViolet;
            this.labelSteps.Font = new System.Drawing.Font("Broadway", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSteps.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelSteps.Location = new System.Drawing.Point(496, 346);
            this.labelSteps.Name = "labelSteps";
            this.labelSteps.Size = new System.Drawing.Size(124, 22);
            this.labelSteps.TabIndex = 1;
            this.labelSteps.Text = "ШАГОВ: 0/6";
            // 
            // listBoxChain
            // 
            this.listBoxChain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.listBoxChain.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxChain.FormattingEnabled = true;
            this.listBoxChain.ItemHeight = 20;
            this.listBoxChain.Location = new System.Drawing.Point(426, 129);
            this.listBoxChain.Name = "listBoxChain";
            this.listBoxChain.Size = new System.Drawing.Size(194, 204);
            this.listBoxChain.TabIndex = 2;
            this.listBoxChain.SelectedIndexChanged += new System.EventHandler(this.listBoxChain_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(69, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "ТЕКУЩЕЕ СЛОВО:";
            // 
            // labelCurrentWord
            // 
            this.labelCurrentWord.AutoSize = true;
            this.labelCurrentWord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.labelCurrentWord.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCurrentWord.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelCurrentWord.Location = new System.Drawing.Point(273, 129);
            this.labelCurrentWord.Name = "labelCurrentWord";
            this.labelCurrentWord.Size = new System.Drawing.Size(73, 20);
            this.labelCurrentWord.TabIndex = 4;
            this.labelCurrentWord.Text = "label2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(69, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "НОВОЕ СЛОВО:";
            // 
            // textBoxNewWord
            // 
            this.textBoxNewWord.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNewWord.Location = new System.Drawing.Point(267, 207);
            this.textBoxNewWord.Name = "textBoxNewWord";
            this.textBoxNewWord.Size = new System.Drawing.Size(111, 27);
            this.textBoxNewWord.TabIndex = 6;
            // 
            // buttonMakeStep
            // 
            this.buttonMakeStep.BackColor = System.Drawing.Color.Blue;
            this.buttonMakeStep.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMakeStep.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMakeStep.Location = new System.Drawing.Point(131, 298);
            this.buttonMakeStep.Name = "buttonMakeStep";
            this.buttonMakeStep.Size = new System.Drawing.Size(168, 33);
            this.buttonMakeStep.TabIndex = 7;
            this.buttonMakeStep.Text = "СДЕЛАТЬ ХОД";
            this.buttonMakeStep.UseVisualStyleBackColor = false;
            this.buttonMakeStep.Click += new System.EventHandler(this.buttonMakeStep_Click);
            // 
            // buttonHint
            // 
            this.buttonHint.BackColor = System.Drawing.Color.Transparent;
            this.buttonHint.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonHint.ForeColor = System.Drawing.SystemColors.Desktop;
            this.buttonHint.Location = new System.Drawing.Point(55, 460);
            this.buttonHint.Name = "buttonHint";
            this.buttonHint.Size = new System.Drawing.Size(137, 30);
            this.buttonHint.TabIndex = 8;
            this.buttonHint.Text = "ПОДСКАЗКА";
            this.buttonHint.UseVisualStyleBackColor = false;
            this.buttonHint.Click += new System.EventHandler(this.buttonHint_Click);
            // 
            // buttonRestart
            // 
            this.buttonRestart.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonRestart.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRestart.Location = new System.Drawing.Point(342, 461);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(150, 30);
            this.buttonRestart.TabIndex = 9;
            this.buttonRestart.Text = "НОВАЯ ИГРА";
            this.buttonRestart.UseVisualStyleBackColor = false;
            this.buttonRestart.Click += new System.EventHandler(this.buttonRestart_Click);
            // 
            // buttonMenu
            // 
            this.buttonMenu.BackColor = System.Drawing.Color.Blue;
            this.buttonMenu.Font = new System.Drawing.Font("Broadway", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMenu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMenu.Location = new System.Drawing.Point(55, 34);
            this.buttonMenu.Name = "buttonMenu";
            this.buttonMenu.Size = new System.Drawing.Size(100, 30);
            this.buttonMenu.TabIndex = 10;
            this.buttonMenu.Text = "МЕНЮ";
            this.buttonMenu.UseVisualStyleBackColor = false;
            this.buttonMenu.Click += new System.EventHandler(this.buttonMenu_Click);
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(732, 553);
            this.Controls.Add(this.buttonMenu);
            this.Controls.Add(this.buttonRestart);
            this.Controls.Add(this.buttonHint);
            this.Controls.Add(this.buttonMakeStep);
            this.Controls.Add(this.textBoxNewWord);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelCurrentWord);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBoxChain);
            this.Controls.Add(this.labelSteps);
            this.Controls.Add(this.labelTarget);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ИГРА - ЦЕПОЧКА СЛОВ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTarget;
        private System.Windows.Forms.Label labelSteps;
        private System.Windows.Forms.ListBox listBoxChain;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelCurrentWord;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxNewWord;
        private System.Windows.Forms.Button buttonMakeStep;
        private System.Windows.Forms.Button buttonHint;
        private System.Windows.Forms.Button buttonRestart;
        private System.Windows.Forms.Button buttonMenu;
    }
}