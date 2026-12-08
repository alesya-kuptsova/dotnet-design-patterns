#nullable enable

namespace CurveCommandEditor
{
    partial class CurveCommandEditorForm
    {


        #region Windows Forms Designer generated code
        private void InitializeComponent()
        {
            this.canvas = new System.Windows.Forms.Panel();
            this.showCurveButton = new System.Windows.Forms.Button();
            this.changeCurveButton = new System.Windows.Forms.Button();
            this.toggleLastButton = new System.Windows.Forms.Button();
            this.undoButton = new System.Windows.Forms.Button();
            this.toggleAllButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // canvas
            // 
            this.canvas.Location = new System.Drawing.Point(31, 28);
            this.canvas.Margin = new System.Windows.Forms.Padding(2);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(449, 374);
            this.canvas.TabIndex = 0;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintCanvas);
            // 
            // showCurveButton
            // 
            this.showCurveButton.Location = new System.Drawing.Point(527, 41);
            this.showCurveButton.Margin = new System.Windows.Forms.Padding(2);
            this.showCurveButton.Name = "showCurveButton";
            this.showCurveButton.Size = new System.Drawing.Size(107, 57);
            this.showCurveButton.TabIndex = 1;
            this.showCurveButton.Text = "Add curve";
            this.showCurveButton.UseVisualStyleBackColor = true;
            this.showCurveButton.Click += new System.EventHandler(this.ShowNewCurve);
            // 
            // changeCurveButton
            // 
            this.changeCurveButton.Location = new System.Drawing.Point(527, 128);
            this.changeCurveButton.Margin = new System.Windows.Forms.Padding(2);
            this.changeCurveButton.Name = "changeCurveButton";
            this.changeCurveButton.Size = new System.Drawing.Size(107, 57);
            this.changeCurveButton.TabIndex = 2;
            this.changeCurveButton.Text = "Change curve";
            this.changeCurveButton.UseVisualStyleBackColor = true;
            this.changeCurveButton.Click += new System.EventHandler(this.ChangeLastCurve);
            // 
            // toggleLastButton
            // 
            this.toggleLastButton.Location = new System.Drawing.Point(527, 214);
            this.toggleLastButton.Margin = new System.Windows.Forms.Padding(2);
            this.toggleLastButton.Name = "toggleLastButton";
            this.toggleLastButton.Size = new System.Drawing.Size(107, 57);
            this.toggleLastButton.TabIndex = 3;
            this.toggleLastButton.Text = "Show last";
            this.toggleLastButton.UseVisualStyleBackColor = true;
            this.toggleLastButton.Click += new System.EventHandler(this.ToggleLastCurve);
            // 
            // undoButton
            // 
            this.undoButton.Location = new System.Drawing.Point(527, 307);
            this.undoButton.Margin = new System.Windows.Forms.Padding(2);
            this.undoButton.Name = "undoButton";
            this.undoButton.Size = new System.Drawing.Size(107, 57);
            this.undoButton.TabIndex = 4;
            this.undoButton.Text = "Undo";
            this.undoButton.UseVisualStyleBackColor = true;
            this.undoButton.Click += new System.EventHandler(this.UndoCommand);
            // 
            // toggleAllButton
            // 
            this.toggleAllButton.Location = new System.Drawing.Point(638, 214);
            this.toggleAllButton.Margin = new System.Windows.Forms.Padding(2);
            this.toggleAllButton.Name = "toggleAllButton";
            this.toggleAllButton.Size = new System.Drawing.Size(150, 54);
            this.toggleAllButton.TabIndex = 5;
            this.toggleAllButton.Text = "Show all";
            this.toggleAllButton.UseVisualStyleBackColor = true;
            this.toggleAllButton.Click += new System.EventHandler(this.ToggleAllCurves);
            // 
            // CurveCommandEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(801, 438);
            this.Controls.Add(this.toggleAllButton);
            this.Controls.Add(this.undoButton);
            this.Controls.Add(this.toggleLastButton);
            this.Controls.Add(this.changeCurveButton);
            this.Controls.Add(this.showCurveButton);
            this.Controls.Add(this.canvas);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "CurveCommandEditorForm";
            this.Text = "Curve Commands";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel canvas = null!;
        private System.Windows.Forms.Button showCurveButton = null!;
        private System.Windows.Forms.Button changeCurveButton = null!;
        private System.Windows.Forms.Button toggleLastButton = null!;
        private System.Windows.Forms.Button undoButton = null!;
        private System.Windows.Forms.Button toggleAllButton = null!;
    }
}
