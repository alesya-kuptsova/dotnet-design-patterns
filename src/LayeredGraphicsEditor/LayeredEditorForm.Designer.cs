#nullable enable

namespace LayeredGraphicsEditor
{
    partial class LayeredEditorForm
    {


        #region Windows Forms Designer generated code
        private void InitializeComponent()
        {
            this.primaryCanvasLabel = new System.Windows.Forms.Label();
            this.primaryLineButton = new System.Windows.Forms.Button();
            this.primaryBezierButton = new System.Windows.Forms.Button();
            this.primaryCanvas = new System.Windows.Forms.Panel();
            this.secondaryCanvas = new System.Windows.Forms.Panel();
            this.savePrimaryButton = new System.Windows.Forms.Button();
            this.secondaryCanvasLabel = new System.Windows.Forms.Label();
            this.saveSecondaryButton = new System.Windows.Forms.Button();
            this.secondaryBezierButton = new System.Windows.Forms.Button();
            this.secondaryLineButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // primaryCanvasLabel
            // 
            this.primaryCanvasLabel.AutoSize = true;
            this.primaryCanvasLabel.Location = new System.Drawing.Point(60, 42);
            this.primaryCanvasLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.primaryCanvasLabel.Name = "primaryCanvasLabel";
            this.primaryCanvasLabel.Size = new System.Drawing.Size(104, 20);
            this.primaryCanvasLabel.TabIndex = 1;
            this.primaryCanvasLabel.Text = "Output field 1";
            // 
            // primaryLineButton
            // 
            this.primaryLineButton.Location = new System.Drawing.Point(909, 66);
            this.primaryLineButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.primaryLineButton.Name = "primaryLineButton";
            this.primaryLineButton.Size = new System.Drawing.Size(162, 61);
            this.primaryLineButton.TabIndex = 2;
            this.primaryLineButton.Text = "Draw Line";
            this.primaryLineButton.UseVisualStyleBackColor = true;
            this.primaryLineButton.Click += new System.EventHandler(this.AddPrimaryLine);
            // 
            // primaryBezierButton
            // 
            this.primaryBezierButton.Location = new System.Drawing.Point(716, 66);
            this.primaryBezierButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.primaryBezierButton.Name = "primaryBezierButton";
            this.primaryBezierButton.Size = new System.Drawing.Size(162, 61);
            this.primaryBezierButton.TabIndex = 3;
            this.primaryBezierButton.Text = "Draw Bézier";
            this.primaryBezierButton.UseVisualStyleBackColor = true;
            this.primaryBezierButton.Click += new System.EventHandler(this.AddPrimaryBezier);
            // 
            // primaryCanvas
            // 
            this.primaryCanvas.Location = new System.Drawing.Point(64, 66);
            this.primaryCanvas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.primaryCanvas.Name = "primaryCanvas";
            this.primaryCanvas.Paint += this.PaintPrimary;
            this.primaryCanvas.Size = new System.Drawing.Size(594, 342);
            this.primaryCanvas.TabIndex = 4;
            // 
            // secondaryCanvas
            // 
            this.secondaryCanvas.Location = new System.Drawing.Point(64, 488);
            this.secondaryCanvas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.secondaryCanvas.Name = "secondaryCanvas";
            this.secondaryCanvas.Paint += this.PaintSecondary;
            this.secondaryCanvas.Size = new System.Drawing.Size(594, 342);
            this.secondaryCanvas.TabIndex = 5;
            // 
            // savePrimaryButton
            // 
            this.savePrimaryButton.Location = new System.Drawing.Point(809, 181);
            this.savePrimaryButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.savePrimaryButton.Name = "savePrimaryButton";
            this.savePrimaryButton.Size = new System.Drawing.Size(162, 69);
            this.savePrimaryButton.TabIndex = 6;
            this.savePrimaryButton.Text = "Save SVG";
            this.savePrimaryButton.UseVisualStyleBackColor = true;
            this.savePrimaryButton.Click += new System.EventHandler(this.SavePrimarySvg);
            // 
            // secondaryCanvasLabel
            // 
            this.secondaryCanvasLabel.AutoSize = true;
            this.secondaryCanvasLabel.Location = new System.Drawing.Point(60, 463);
            this.secondaryCanvasLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.secondaryCanvasLabel.Name = "secondaryCanvasLabel";
            this.secondaryCanvasLabel.Size = new System.Drawing.Size(104, 20);
            this.secondaryCanvasLabel.TabIndex = 7;
            this.secondaryCanvasLabel.Text = "Output field 2";
            // 
            // saveSecondaryButton
            // 
            this.saveSecondaryButton.Location = new System.Drawing.Point(809, 583);
            this.saveSecondaryButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.saveSecondaryButton.Name = "saveSecondaryButton";
            this.saveSecondaryButton.Size = new System.Drawing.Size(162, 69);
            this.saveSecondaryButton.TabIndex = 10;
            this.saveSecondaryButton.Text = "Save SVG";
            this.saveSecondaryButton.UseVisualStyleBackColor = true;
            this.saveSecondaryButton.Click += new System.EventHandler(this.SaveSecondarySvg);
            // 
            // secondaryBezierButton
            // 
            this.secondaryBezierButton.Location = new System.Drawing.Point(909, 488);
            this.secondaryBezierButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.secondaryBezierButton.Name = "secondaryBezierButton";
            this.secondaryBezierButton.Size = new System.Drawing.Size(162, 61);
            this.secondaryBezierButton.TabIndex = 9;
            this.secondaryBezierButton.Text = "Draw Bézier";
            this.secondaryBezierButton.UseVisualStyleBackColor = true;
            this.secondaryBezierButton.Click += new System.EventHandler(this.AddSecondaryBezier);
            // 
            // secondaryLineButton
            // 
            this.secondaryLineButton.Location = new System.Drawing.Point(716, 488);
            this.secondaryLineButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.secondaryLineButton.Name = "secondaryLineButton";
            this.secondaryLineButton.Size = new System.Drawing.Size(162, 61);
            this.secondaryLineButton.TabIndex = 8;
            this.secondaryLineButton.Text = "Draw Line";
            this.secondaryLineButton.UseVisualStyleBackColor = true;
            this.secondaryLineButton.Click += new System.EventHandler(this.AddSecondaryLine);
            // 
            // LayeredEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1108, 880);
            this.Controls.Add(this.saveSecondaryButton);
            this.Controls.Add(this.secondaryBezierButton);
            this.Controls.Add(this.secondaryLineButton);
            this.Controls.Add(this.secondaryCanvasLabel);
            this.Controls.Add(this.savePrimaryButton);
            this.Controls.Add(this.secondaryCanvas);
            this.Controls.Add(this.primaryCanvas);
            this.Controls.Add(this.primaryBezierButton);
            this.Controls.Add(this.primaryLineButton);
            this.Controls.Add(this.primaryCanvasLabel);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "LayeredEditorForm";
            this.Text = "Layered Graphics Editor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label primaryCanvasLabel = null!;
        private System.Windows.Forms.Button primaryLineButton = null!;
        private System.Windows.Forms.Button primaryBezierButton = null!;
        private System.Windows.Forms.Panel primaryCanvas = null!;
        private System.Windows.Forms.Panel secondaryCanvas = null!;
        private System.Windows.Forms.Button savePrimaryButton = null!;
        private System.Windows.Forms.Label secondaryCanvasLabel = null!;
        private System.Windows.Forms.Button saveSecondaryButton = null!;
        private System.Windows.Forms.Button secondaryBezierButton = null!;
        private System.Windows.Forms.Button secondaryLineButton = null!;
    }
}
