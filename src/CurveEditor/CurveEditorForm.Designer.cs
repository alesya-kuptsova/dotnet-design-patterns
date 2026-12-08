#nullable enable

namespace CurveEditor
{
    partial class CurveEditorForm
    {


        #region Windows Forms Designer generated code
        private void InitializeComponent()
        {
            this.primaryCanvas = new System.Windows.Forms.Panel();
            this.secondaryCanvas = new System.Windows.Forms.Panel();
            this.savePrimaryButton = new System.Windows.Forms.Button();
            this.saveSecondaryButton = new System.Windows.Forms.Button();
            this.primaryCanvasLabel = new System.Windows.Forms.Label();
            this.secondaryCanvasLabel = new System.Windows.Forms.Label();
            this.generateButton = new System.Windows.Forms.Button();
            this.measurementIndexInput = new System.Windows.Forms.TextBox();
            this.parameterInput = new System.Windows.Forms.TextBox();
            this.measurementIndexLabel = new System.Windows.Forms.Label();
            this.parameterLabel = new System.Windows.Forms.Label();
            this.lengthButton = new System.Windows.Forms.Button();
            this.lengthInput = new System.Windows.Forms.TextBox();
            this.lengthLabel = new System.Windows.Forms.Label();
            this.parameterButton = new System.Windows.Forms.Button();
            this.midpointButton = new System.Windows.Forms.Button();
            this.addFragmentButton = new System.Windows.Forms.Button();
            this.fragmentStartLabel = new System.Windows.Forms.Label();
            this.fragmentEndLabel = new System.Windows.Forms.Label();
            this.fragmentStartInput = new System.Windows.Forms.TextBox();
            this.fragmentEndInput = new System.Windows.Forms.TextBox();
            this.fragmentCurveIndexInput = new System.Windows.Forms.TextBox();
            this.fragmentCurveIndexLabel = new System.Windows.Forms.Label();
            this.translateButton = new System.Windows.Forms.Button();
            this.offsetXInput = new System.Windows.Forms.TextBox();
            this.offsetYInput = new System.Windows.Forms.TextBox();
            this.offsetLabel = new System.Windows.Forms.Label();
            this.joinButton = new System.Windows.Forms.Button();
            this.reverseButton = new System.Windows.Forms.Button();
            this.fragmentIndexLabel = new System.Windows.Forms.Label();
            this.fragmentIndexInput = new System.Windows.Forms.TextBox();
            this.joinIndexInput = new System.Windows.Forms.TextBox();
            this.joinIndexLabel = new System.Windows.Forms.Label();
            this.buildChainButton = new System.Windows.Forms.Button();
            this.chainThirdIndexInput = new System.Windows.Forms.TextBox();
            this.chainSecondIndexInput = new System.Windows.Forms.TextBox();
            this.chainFirstIndexInput = new System.Windows.Forms.TextBox();
            this.chainIndicesLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // primaryCanvas
            // 
            this.primaryCanvas.Location = new System.Drawing.Point(12, 38);
            this.primaryCanvas.Name = "primaryCanvas";
            this.primaryCanvas.Size = new System.Drawing.Size(452, 221);
            this.primaryCanvas.TabIndex = 0;
            this.primaryCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintPrimary);
            // 
            // secondaryCanvas
            // 
            this.secondaryCanvas.Location = new System.Drawing.Point(12, 292);
            this.secondaryCanvas.Name = "secondaryCanvas";
            this.secondaryCanvas.Size = new System.Drawing.Size(452, 250);
            this.secondaryCanvas.TabIndex = 1;
            this.secondaryCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.PaintSecondary);
            // 
            // savePrimaryButton
            // 
            this.savePrimaryButton.Location = new System.Drawing.Point(470, 221);
            this.savePrimaryButton.Name = "savePrimaryButton";
            this.savePrimaryButton.Size = new System.Drawing.Size(172, 38);
            this.savePrimaryButton.TabIndex = 2;
            this.savePrimaryButton.Text = "Save SVG";
            this.savePrimaryButton.UseVisualStyleBackColor = true;
            this.savePrimaryButton.Click += new System.EventHandler(this.SavePrimarySvg);
            // 
            // saveSecondaryButton
            // 
            this.saveSecondaryButton.Location = new System.Drawing.Point(470, 503);
            this.saveSecondaryButton.Name = "saveSecondaryButton";
            this.saveSecondaryButton.Size = new System.Drawing.Size(172, 39);
            this.saveSecondaryButton.TabIndex = 3;
            this.saveSecondaryButton.Text = "Save SVG";
            this.saveSecondaryButton.UseVisualStyleBackColor = true;
            this.saveSecondaryButton.Click += new System.EventHandler(this.SaveSecondarySvg);
            // 
            // primaryCanvasLabel
            // 
            this.primaryCanvasLabel.AutoSize = true;
            this.primaryCanvasLabel.Location = new System.Drawing.Point(12, 22);
            this.primaryCanvasLabel.Name = "primaryCanvasLabel";
            this.primaryCanvasLabel.Size = new System.Drawing.Size(53, 13);
            this.primaryCanvasLabel.TabIndex = 0;
            this.primaryCanvasLabel.Text = "Scheme 1";
            // 
            // secondaryCanvasLabel
            // 
            this.secondaryCanvasLabel.AutoSize = true;
            this.secondaryCanvasLabel.Location = new System.Drawing.Point(15, 276);
            this.secondaryCanvasLabel.Name = "secondaryCanvasLabel";
            this.secondaryCanvasLabel.Size = new System.Drawing.Size(53, 13);
            this.secondaryCanvasLabel.TabIndex = 4;
            this.secondaryCanvasLabel.Text = "Scheme 2";
            // 
            // generateButton
            // 
            this.generateButton.Location = new System.Drawing.Point(485, 59);
            this.generateButton.Name = "generateButton";
            this.generateButton.Size = new System.Drawing.Size(124, 129);
            this.generateButton.TabIndex = 5;
            this.generateButton.Text = "Generate curves";
            this.generateButton.UseVisualStyleBackColor = true;
            this.generateButton.Click += new System.EventHandler(this.GenerateCurves);
            // 
            // measurementIndexInput
            // 
            this.measurementIndexInput.Location = new System.Drawing.Point(485, 304);
            this.measurementIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.measurementIndexInput.Name = "measurementIndexInput";
            this.measurementIndexInput.Text = "0";
            this.measurementIndexInput.Size = new System.Drawing.Size(83, 20);
            this.measurementIndexInput.TabIndex = 6;
            // 
            // parameterInput
            // 
            this.parameterInput.Location = new System.Drawing.Point(485, 348);
            this.parameterInput.Margin = new System.Windows.Forms.Padding(2);
            this.parameterInput.Name = "parameterInput";
            this.parameterInput.Text = "0.5";
            this.parameterInput.Size = new System.Drawing.Size(83, 20);
            this.parameterInput.TabIndex = 7;
            // 
            // 
            // 
            // measurementIndexLabel
            // 
            this.measurementIndexLabel.AutoSize = true;
            this.measurementIndexLabel.Location = new System.Drawing.Point(487, 289);
            this.measurementIndexLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.measurementIndexLabel.Name = "measurementIndexLabel";
            this.measurementIndexLabel.Size = new System.Drawing.Size(83, 13);
            this.measurementIndexLabel.TabIndex = 9;
            this.measurementIndexLabel.Text = "Curve index:";
            // 
            // parameterLabel
            // 
            this.parameterLabel.AutoSize = true;
            this.parameterLabel.Location = new System.Drawing.Point(487, 333);
            this.parameterLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.parameterLabel.Name = "parameterLabel";
            this.parameterLabel.Size = new System.Drawing.Size(64, 13);
            this.parameterLabel.TabIndex = 10;
            this.parameterLabel.Text = "Parameter t:";
            // 
            // lengthButton
            // 
            this.lengthButton.Location = new System.Drawing.Point(483, 378);
            this.lengthButton.Name = "lengthButton";
            this.lengthButton.Size = new System.Drawing.Size(84, 30);
            this.lengthButton.TabIndex = 11;
            this.lengthButton.Text = "Get length";
            this.lengthButton.UseVisualStyleBackColor = true;
            this.lengthButton.Click += new System.EventHandler(this.CalculateLength);
            // 
            // lengthInput
            // 
            this.lengthInput.Location = new System.Drawing.Point(485, 436);
            this.lengthInput.Margin = new System.Windows.Forms.Padding(2);
            this.lengthInput.Name = "lengthInput";
            this.lengthInput.Size = new System.Drawing.Size(83, 20);
            this.lengthInput.TabIndex = 12;
            // 
            // lengthLabel
            // 
            this.lengthLabel.AutoSize = true;
            this.lengthLabel.Location = new System.Drawing.Point(487, 421);
            this.lengthLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lengthLabel.Name = "lengthLabel";
            this.lengthLabel.Size = new System.Drawing.Size(52, 13);
            this.lengthLabel.TabIndex = 13;
            this.lengthLabel.Text = "Length:";
            // 
            // parameterButton
            // 
            this.parameterButton.Location = new System.Drawing.Point(573, 378);
            this.parameterButton.Name = "parameterButton";
            this.parameterButton.Size = new System.Drawing.Size(84, 30);
            this.parameterButton.TabIndex = 14;
            this.parameterButton.Text = "Find t";
            this.parameterButton.UseVisualStyleBackColor = true;
            this.parameterButton.Click += new System.EventHandler(this.CalculateParameter);
            // 
            // midpointButton
            // 
            this.midpointButton.Location = new System.Drawing.Point(573, 297);
            this.midpointButton.Name = "midpointButton";
            this.midpointButton.Size = new System.Drawing.Size(84, 30);
            this.midpointButton.TabIndex = 15;
            this.midpointButton.Text = "Midpoint";
            this.midpointButton.UseVisualStyleBackColor = true;
            this.midpointButton.Click += new System.EventHandler(this.MarkMidpoint);
            // 
            // addFragmentButton
            // 
            this.addFragmentButton.Location = new System.Drawing.Point(795, 59);
            this.addFragmentButton.Name = "addFragmentButton";
            this.addFragmentButton.Size = new System.Drawing.Size(98, 27);
            this.addFragmentButton.TabIndex = 16;
            this.addFragmentButton.Text = "Add fragment";
            this.addFragmentButton.UseVisualStyleBackColor = true;
            this.addFragmentButton.Click += new System.EventHandler(this.AddFragment);
            // 
            // fragmentStartLabel
            // 
            this.fragmentStartLabel.AutoSize = true;
            this.fragmentStartLabel.Location = new System.Drawing.Point(634, 59);
            this.fragmentStartLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.fragmentStartLabel.Name = "fragmentStartLabel";
            this.fragmentStartLabel.Size = new System.Drawing.Size(23, 13);
            this.fragmentStartLabel.TabIndex = 17;
            this.fragmentStartLabel.Text = "From:";
            // 
            // fragmentEndLabel
            // 
            this.fragmentEndLabel.AutoSize = true;
            this.fragmentEndLabel.Location = new System.Drawing.Point(678, 59);
            this.fragmentEndLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.fragmentEndLabel.Name = "fragmentEndLabel";
            this.fragmentEndLabel.Size = new System.Drawing.Size(25, 13);
            this.fragmentEndLabel.TabIndex = 18;
            this.fragmentEndLabel.Text = "To:";
            // 
            // fragmentStartInput
            // 
            this.fragmentStartInput.Location = new System.Drawing.Point(637, 74);
            this.fragmentStartInput.Margin = new System.Windows.Forms.Padding(2);
            this.fragmentStartInput.Name = "fragmentStartInput";
            this.fragmentStartInput.Text = "0";
            this.fragmentStartInput.Size = new System.Drawing.Size(29, 20);
            this.fragmentStartInput.TabIndex = 19;
            // 
            // fragmentEndInput
            // 
            this.fragmentEndInput.Location = new System.Drawing.Point(681, 74);
            this.fragmentEndInput.Margin = new System.Windows.Forms.Padding(2);
            this.fragmentEndInput.Name = "fragmentEndInput";
            this.fragmentEndInput.Text = "1";
            this.fragmentEndInput.Size = new System.Drawing.Size(29, 20);
            this.fragmentEndInput.TabIndex = 20;
            // 
            // fragmentCurveIndexInput
            // 
            this.fragmentCurveIndexInput.Location = new System.Drawing.Point(637, 120);
            this.fragmentCurveIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.fragmentCurveIndexInput.Name = "fragmentCurveIndexInput";
            this.fragmentCurveIndexInput.Text = "0";
            this.fragmentCurveIndexInput.Size = new System.Drawing.Size(83, 20);
            this.fragmentCurveIndexInput.TabIndex = 21;
            // 
            // fragmentCurveIndexLabel
            // 
            this.fragmentCurveIndexLabel.AutoSize = true;
            this.fragmentCurveIndexLabel.Location = new System.Drawing.Point(634, 105);
            this.fragmentCurveIndexLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.fragmentCurveIndexLabel.Name = "fragmentCurveIndexLabel";
            this.fragmentCurveIndexLabel.Size = new System.Drawing.Size(83, 13);
            this.fragmentCurveIndexLabel.TabIndex = 22;
            this.fragmentCurveIndexLabel.Text = "Curve index:";
            // 
            // translateButton
            // 
            this.translateButton.Location = new System.Drawing.Point(795, 89);
            this.translateButton.Name = "translateButton";
            this.translateButton.Size = new System.Drawing.Size(99, 35);
            this.translateButton.TabIndex = 23;
            this.translateButton.Text = "Translate";
            this.translateButton.UseVisualStyleBackColor = true;
            this.translateButton.Click += new System.EventHandler(this.TranslateFragment);
            // 
            // offsetXInput
            // 
            this.offsetXInput.Location = new System.Drawing.Point(711, 154);
            this.offsetXInput.Margin = new System.Windows.Forms.Padding(2);
            this.offsetXInput.AccessibleName = "Horizontal pixel offset";
            this.offsetXInput.Name = "offsetXInput";
            this.offsetXInput.Text = "0";
            this.offsetXInput.Size = new System.Drawing.Size(29, 20);
            this.offsetXInput.TabIndex = 24;
            // 
            // offsetYInput
            // 
            this.offsetYInput.Location = new System.Drawing.Point(743, 154);
            this.offsetYInput.Margin = new System.Windows.Forms.Padding(2);
            this.offsetYInput.AccessibleName = "Vertical pixel offset";
            this.offsetYInput.Name = "offsetYInput";
            this.offsetYInput.Text = "0";
            this.offsetYInput.Size = new System.Drawing.Size(29, 20);
            this.offsetYInput.TabIndex = 25;
            // 
            // offsetLabel
            // 
            this.offsetLabel.AutoSize = true;
            this.offsetLabel.Location = new System.Drawing.Point(634, 156);
            this.offsetLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.offsetLabel.Name = "offsetLabel";
            this.offsetLabel.Size = new System.Drawing.Size(72, 13);
            this.offsetLabel.TabIndex = 26;
            this.offsetLabel.Text = "Offset X, Y:";
            // 
            // joinButton
            // 
            this.joinButton.Location = new System.Drawing.Point(795, 167);
            this.joinButton.Name = "joinButton";
            this.joinButton.Size = new System.Drawing.Size(97, 31);
            this.joinButton.TabIndex = 29;
            this.joinButton.Text = "Join";
            this.joinButton.UseVisualStyleBackColor = true;
            this.joinButton.Click += new System.EventHandler(this.JoinFragments);
            // 
            // reverseButton
            // 
            this.reverseButton.Location = new System.Drawing.Point(795, 130);
            this.reverseButton.Name = "reverseButton";
            this.reverseButton.Size = new System.Drawing.Size(97, 31);
            this.reverseButton.TabIndex = 30;
            this.reverseButton.Text = "Reverse";
            this.reverseButton.UseVisualStyleBackColor = true;
            this.reverseButton.Click += new System.EventHandler(this.ReverseFragment);
            // 
            // fragmentIndexLabel
            // 
            this.fragmentIndexLabel.AutoSize = true;
            this.fragmentIndexLabel.Location = new System.Drawing.Point(634, 185);
            this.fragmentIndexLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.fragmentIndexLabel.Name = "fragmentIndexLabel";
            this.fragmentIndexLabel.Size = new System.Drawing.Size(103, 13);
            this.fragmentIndexLabel.TabIndex = 31;
            this.fragmentIndexLabel.Text = "Fragment index:";
            // 
            // fragmentIndexInput
            // 
            this.fragmentIndexInput.Location = new System.Drawing.Point(743, 178);
            this.fragmentIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.fragmentIndexInput.AccessibleName = "Source index for Translate or translated index for Reverse and Join";
            this.fragmentIndexInput.Name = "fragmentIndexInput";
            this.fragmentIndexInput.Text = "0";
            this.fragmentIndexInput.Size = new System.Drawing.Size(29, 20);
            this.fragmentIndexInput.TabIndex = 32;
            // 
            // joinIndexInput
            // 
            this.joinIndexInput.Location = new System.Drawing.Point(743, 202);
            this.joinIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.joinIndexInput.AccessibleName = "Second translated fragment index";
            this.joinIndexInput.Name = "joinIndexInput";
            this.joinIndexInput.Text = "1";
            this.joinIndexInput.Size = new System.Drawing.Size(29, 20);
            this.joinIndexInput.TabIndex = 33;
            // 
            // joinIndexLabel
            // 
            this.joinIndexLabel.AutoSize = true;
            this.joinIndexLabel.Location = new System.Drawing.Point(634, 205);
            this.joinIndexLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.joinIndexLabel.Name = "joinIndexLabel";
            this.joinIndexLabel.Size = new System.Drawing.Size(101, 13);
            this.joinIndexLabel.TabIndex = 34;
            this.joinIndexLabel.Text = "Join with index:";
            // 
            // buildChainButton
            // 
            this.buildChainButton.Location = new System.Drawing.Point(797, 309);
            this.buildChainButton.Name = "buildChainButton";
            this.buildChainButton.Size = new System.Drawing.Size(97, 31);
            this.buildChainButton.TabIndex = 39;
            this.buildChainButton.Text = "Build chain";
            this.buildChainButton.UseVisualStyleBackColor = true;
            this.buildChainButton.Click += new System.EventHandler(this.BuildChain);
            // 
            // chainThirdIndexInput
            // 
            this.chainThirdIndexInput.Location = new System.Drawing.Point(863, 284);
            this.chainThirdIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.chainThirdIndexInput.AccessibleName = "Third chain curve index";
            this.chainThirdIndexInput.Name = "chainThirdIndexInput";
            this.chainThirdIndexInput.Size = new System.Drawing.Size(29, 20);
            this.chainThirdIndexInput.TabIndex = 38;
            this.chainThirdIndexInput.Text = "2";
            // 
            // chainSecondIndexInput
            // 
            this.chainSecondIndexInput.Location = new System.Drawing.Point(830, 284);
            this.chainSecondIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.chainSecondIndexInput.AccessibleName = "Second chain curve index";
            this.chainSecondIndexInput.Name = "chainSecondIndexInput";
            this.chainSecondIndexInput.Size = new System.Drawing.Size(29, 20);
            this.chainSecondIndexInput.TabIndex = 37;
            this.chainSecondIndexInput.Text = "1";
            // 
            // chainFirstIndexInput
            // 
            this.chainFirstIndexInput.Location = new System.Drawing.Point(798, 284);
            this.chainFirstIndexInput.Margin = new System.Windows.Forms.Padding(2);
            this.chainFirstIndexInput.AccessibleName = "First chain curve index";
            this.chainFirstIndexInput.Name = "chainFirstIndexInput";
            this.chainFirstIndexInput.Size = new System.Drawing.Size(29, 20);
            this.chainFirstIndexInput.TabIndex = 36;
            this.chainFirstIndexInput.Text = "0";
            // 
            // CurveEditorForm
            // 
            this.chainIndicesLabel.AutoSize = true;
            this.chainIndicesLabel.Location = new System.Drawing.Point(795, 267);
            this.chainIndicesLabel.Name = "chainIndicesLabel";
            this.chainIndicesLabel.Size = new System.Drawing.Size(105, 13);
            this.chainIndicesLabel.TabIndex = 28;
            this.chainIndicesLabel.Text = "Chain curve indices";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(951, 554);
            this.Controls.Add(this.chainIndicesLabel);
            this.Controls.Add(this.chainThirdIndexInput);
            this.Controls.Add(this.chainSecondIndexInput);
            this.Controls.Add(this.chainFirstIndexInput);
            this.Controls.Add(this.buildChainButton);
            this.Controls.Add(this.joinIndexLabel);
            this.Controls.Add(this.joinIndexInput);
            this.Controls.Add(this.fragmentIndexInput);
            this.Controls.Add(this.fragmentIndexLabel);
            this.Controls.Add(this.reverseButton);
            this.Controls.Add(this.joinButton);
            this.Controls.Add(this.offsetLabel);
            this.Controls.Add(this.offsetYInput);
            this.Controls.Add(this.offsetXInput);
            this.Controls.Add(this.translateButton);
            this.Controls.Add(this.fragmentCurveIndexLabel);
            this.Controls.Add(this.fragmentCurveIndexInput);
            this.Controls.Add(this.fragmentEndInput);
            this.Controls.Add(this.fragmentStartInput);
            this.Controls.Add(this.fragmentEndLabel);
            this.Controls.Add(this.fragmentStartLabel);
            this.Controls.Add(this.addFragmentButton);
            this.Controls.Add(this.midpointButton);
            this.Controls.Add(this.parameterButton);
            this.Controls.Add(this.lengthLabel);
            this.Controls.Add(this.lengthInput);
            this.Controls.Add(this.lengthButton);
            this.Controls.Add(this.parameterLabel);
            this.Controls.Add(this.measurementIndexLabel);
            this.Controls.Add(this.parameterInput);
            this.Controls.Add(this.measurementIndexInput);
            this.Controls.Add(this.generateButton);
            this.Controls.Add(this.secondaryCanvasLabel);
            this.Controls.Add(this.primaryCanvasLabel);
            this.Controls.Add(this.saveSecondaryButton);
            this.Controls.Add(this.savePrimaryButton);
            this.Controls.Add(this.secondaryCanvas);
            this.Controls.Add(this.primaryCanvas);
            this.Name = "CurveEditorForm";
            this.Text = "Curve Editor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel primaryCanvas = null!;
        private System.Windows.Forms.Panel secondaryCanvas = null!;
        private System.Windows.Forms.Button savePrimaryButton = null!;
        private System.Windows.Forms.Button saveSecondaryButton = null!;
        private System.Windows.Forms.Label primaryCanvasLabel = null!;
        private System.Windows.Forms.Label secondaryCanvasLabel = null!;
        private System.Windows.Forms.Button generateButton = null!;
        private System.Windows.Forms.TextBox measurementIndexInput = null!;
        private System.Windows.Forms.TextBox parameterInput = null!;
        private System.Windows.Forms.Label measurementIndexLabel = null!;
        private System.Windows.Forms.Label parameterLabel = null!;
        private System.Windows.Forms.Button lengthButton = null!;
        private System.Windows.Forms.TextBox lengthInput = null!;
        private System.Windows.Forms.Label lengthLabel = null!;
        private System.Windows.Forms.Button parameterButton = null!;
        private System.Windows.Forms.Button midpointButton = null!;
        private System.Windows.Forms.Button addFragmentButton = null!;
        private System.Windows.Forms.Label fragmentStartLabel = null!;
        private System.Windows.Forms.Label fragmentEndLabel = null!;
        private System.Windows.Forms.TextBox fragmentStartInput = null!;
        private System.Windows.Forms.TextBox fragmentEndInput = null!;
        private System.Windows.Forms.TextBox fragmentCurveIndexInput = null!;
        private System.Windows.Forms.Label fragmentCurveIndexLabel = null!;
        private System.Windows.Forms.Button translateButton = null!;
        private System.Windows.Forms.TextBox offsetXInput = null!;
        private System.Windows.Forms.TextBox offsetYInput = null!;
        private System.Windows.Forms.Label offsetLabel = null!;
        private System.Windows.Forms.Button joinButton = null!;
        private System.Windows.Forms.Button reverseButton = null!;
        private System.Windows.Forms.Label fragmentIndexLabel = null!;
        private System.Windows.Forms.TextBox fragmentIndexInput = null!;
        private System.Windows.Forms.TextBox joinIndexInput = null!;
        private System.Windows.Forms.Label joinIndexLabel = null!;
        private System.Windows.Forms.Button buildChainButton = null!;
        private System.Windows.Forms.TextBox chainThirdIndexInput = null!;
        private System.Windows.Forms.TextBox chainSecondIndexInput = null!;
        private System.Windows.Forms.TextBox chainFirstIndexInput = null!;
        private System.Windows.Forms.Label chainIndicesLabel = null!;
    }
}
