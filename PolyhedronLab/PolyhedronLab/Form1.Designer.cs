namespace PolyhedronLab
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelLeft = new Panel();
            lblStatus = new Label();
            tabControl = new TabControl();
            tabMain = new TabPage();
            lblShape = new Label();
            cmbShape = new ComboBox();
            btnLoad = new Button();
            btnSave = new Button();
            lblOp = new Label();
            cmbOp = new ComboBox();
            lblParams = new Label();
            txtParams = new TextBox();
            btnApply = new Button();
            btnReset = new Button();
            btnUndo = new Button();
            lblLightPos = new Label();
            txtLightPos = new TextBox();
            lblLightColor = new Label();
            txtLightColor = new TextBox();
            lblObjectColor = new Label();
            txtObjectColor = new TextBox();
            btnApplyLight = new Button();
            chkPhong = new CheckBox();
            chkTexture = new CheckBox();
            grpProjection = new GroupBox();
            rbAxonometric = new RadioButton();
            rbPerspective = new RadioButton();
            canvas = new PictureBox();
            panelLeft.SuspendLayout();
            tabControl.SuspendLayout();
            tabMain.SuspendLayout();
            grpProjection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)canvas).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = SystemColors.Control;
            panelLeft.Controls.Add(lblStatus);
            panelLeft.Controls.Add(tabControl);
            panelLeft.Controls.Add(grpProjection);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(10, 12, 10, 12);
            panelLeft.Size = new Size(388, 875);
            panelLeft.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.LightGray;
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(10, 638);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(368, 38);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Готово";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabMain);
            tabControl.Dock = DockStyle.Top;
            tabControl.Location = new Point(10, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(368, 626);
            tabControl.TabIndex = 1;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(lblShape);
            tabMain.Controls.Add(cmbShape);
            tabMain.Controls.Add(btnLoad);
            tabMain.Controls.Add(btnSave);
            tabMain.Controls.Add(lblOp);
            tabMain.Controls.Add(cmbOp);
            tabMain.Controls.Add(lblParams);
            tabMain.Controls.Add(txtParams);
            tabMain.Controls.Add(btnApply);
            tabMain.Controls.Add(btnReset);
            tabMain.Controls.Add(btnUndo);
            tabMain.Controls.Add(lblLightPos);
            tabMain.Controls.Add(txtLightPos);
            tabMain.Controls.Add(lblLightColor);
            tabMain.Controls.Add(txtLightColor);
            tabMain.Controls.Add(lblObjectColor);
            tabMain.Controls.Add(txtObjectColor);
            tabMain.Controls.Add(btnApplyLight);
            tabMain.Controls.Add(chkPhong);
            tabMain.Controls.Add(chkTexture);
            tabMain.Location = new Point(4, 29);
            tabMain.Name = "tabMain";
            tabMain.Size = new Size(360, 593);
            tabMain.TabIndex = 0;
            tabMain.Text = "Освещение";
            // 
            // lblShape
            // 
            lblShape.Location = new Point(10, 19);
            lblShape.Name = "lblShape";
            lblShape.Size = new Size(100, 25);
            lblShape.TabIndex = 0;
            lblShape.Text = "Многогранник:";
            // 
            // cmbShape
            // 
            cmbShape.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbShape.Items.AddRange(new object[] { "Тетраэдр", "Гексаэдр (куб)", "Октаэдр", "Икосаэдр", "Додекаэдр" });
            cmbShape.Location = new Point(10, 48);
            cmbShape.Name = "cmbShape";
            cmbShape.Size = new Size(157, 28);
            cmbShape.TabIndex = 1;
            cmbShape.SelectedIndexChanged += cmbShape_SelectedIndexChanged;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(166, 48);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(91, 30);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Загрузить...";
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(263, 48);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 30);
            btnSave.TabIndex = 3;
            btnSave.Text = "Сохранить...";
            btnSave.Click += btnSave_Click;
            // 
            // lblOp
            // 
            lblOp.Location = new Point(10, 94);
            lblOp.Name = "lblOp";
            lblOp.Size = new Size(150, 25);
            lblOp.TabIndex = 4;
            lblOp.Text = "Преобразование:";
            // 
            // cmbOp
            // 
            cmbOp.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOp.Items.AddRange(new object[] { "Смещение (dx,dy,dz)", "Масштаб (sx,sy,sz)", "Поворот вокруг X (угол°)", "Поворот вокруг Y (угол°)", "Поворот вокруг Z (угол°)" });
            cmbOp.Location = new Point(10, 122);
            cmbOp.Name = "cmbOp";
            cmbOp.Size = new Size(285, 28);
            cmbOp.TabIndex = 5;
            // 
            // lblParams
            // 
            lblParams.Location = new Point(10, 169);
            lblParams.Name = "lblParams";
            lblParams.Size = new Size(270, 25);
            lblParams.TabIndex = 6;
            lblParams.Text = "Параметры (через запятую):";
            // 
            // txtParams
            // 
            txtParams.Location = new Point(10, 198);
            txtParams.Name = "txtParams";
            txtParams.Size = new Size(285, 27);
            txtParams.TabIndex = 7;
            txtParams.Text = "0,0,0";
            // 
            // btnApply
            // 
            btnApply.Location = new Point(10, 244);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(130, 40);
            btnApply.TabIndex = 8;
            btnApply.Text = "Применить";
            btnApply.Click += btnApply_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(150, 244);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(130, 40);
            btnReset.TabIndex = 9;
            btnReset.Text = "Сброс";
            btnReset.Click += btnReset_Click;
            // 
            // btnUndo
            // 
            btnUndo.Location = new Point(10, 294);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(270, 40);
            btnUndo.TabIndex = 10;
            btnUndo.Text = "Отменить последнее действие";
            btnUndo.Click += btnUndo_Click;
            // 
            // lblLightPos
            // 
            lblLightPos.Location = new Point(10, 340);
            lblLightPos.Name = "lblLightPos";
            lblLightPos.Size = new Size(200, 25);
            lblLightPos.TabIndex = 11;
            lblLightPos.Text = "Позиция источника (x,y,z):";
            // 
            // txtLightPos
            // 
            txtLightPos.Location = new Point(10, 365);
            txtLightPos.Name = "txtLightPos";
            txtLightPos.Size = new Size(285, 27);
            txtLightPos.TabIndex = 12;
            txtLightPos.Text = "5,5,5";
            // 
            // lblLightColor
            // 
            lblLightColor.Location = new Point(10, 395);
            lblLightColor.Name = "lblLightColor";
            lblLightColor.Size = new Size(200, 25);
            lblLightColor.TabIndex = 13;
            lblLightColor.Text = "Цвет источника (R,G,B):";
            // 
            // txtLightColor
            // 
            txtLightColor.Location = new Point(10, 420);
            txtLightColor.Name = "txtLightColor";
            txtLightColor.Size = new Size(285, 27);
            txtLightColor.TabIndex = 14;
            txtLightColor.Text = "255,255,255";
            // 
            // lblObjectColor
            // 
            lblObjectColor.Location = new Point(10, 450);
            lblObjectColor.Name = "lblObjectColor";
            lblObjectColor.Size = new Size(200, 25);
            lblObjectColor.TabIndex = 15;
            lblObjectColor.Text = "Цвет объекта (R,G,B):";
            // 
            // txtObjectColor
            // 
            txtObjectColor.Location = new Point(10, 475);
            txtObjectColor.Name = "txtObjectColor";
            txtObjectColor.Size = new Size(285, 27);
            txtObjectColor.TabIndex = 16;
            txtObjectColor.Text = "70,130,180";
            // 
            // btnApplyLight
            // 
            btnApplyLight.Location = new Point(10, 510);
            btnApplyLight.Name = "btnApplyLight";
            btnApplyLight.Size = new Size(270, 35);
            btnApplyLight.TabIndex = 17;
            btnApplyLight.Text = "Применить свет и цвет";
            btnApplyLight.Click += btnApplyLight_Click;
            // 
            // chkPhong
            // 
            chkPhong.Checked = true;
            chkPhong.CheckState = CheckState.Checked;
            chkPhong.Location = new Point(10, 550);
            chkPhong.Name = "chkPhong";
            chkPhong.Size = new Size(280, 25);
            chkPhong.TabIndex = 18;
            chkPhong.Text = "Шейдинг Фонга (вместо Гуро)";
            chkPhong.CheckedChanged += chkRenderMode_Changed;
            // 
            // chkTexture
            // 
            chkTexture.Checked = true;
            chkTexture.CheckState = CheckState.Checked;
            chkTexture.Location = new Point(10, 575);
            chkTexture.Name = "chkTexture";
            chkTexture.Size = new Size(280, 25);
            chkTexture.TabIndex = 19;
            chkTexture.Text = "Наложить текстуру";
            chkTexture.CheckedChanged += chkRenderMode_Changed;
            // 
            // grpProjection
            // 
            grpProjection.Controls.Add(rbAxonometric);
            grpProjection.Controls.Add(rbPerspective);
            grpProjection.Location = new Point(14, 696);
            grpProjection.Name = "grpProjection";
            grpProjection.Size = new Size(270, 88);
            grpProjection.TabIndex = 2;
            grpProjection.TabStop = false;
            grpProjection.Text = "Проекция";
            // 
            // rbAxonometric
            // 
            rbAxonometric.Checked = true;
            rbAxonometric.Location = new Point(10, 25);
            rbAxonometric.Name = "rbAxonometric";
            rbAxonometric.Size = new Size(180, 25);
            rbAxonometric.TabIndex = 0;
            rbAxonometric.TabStop = true;
            rbAxonometric.Text = "Аксонометрическая";
            rbAxonometric.CheckedChanged += rbProjection_CheckedChanged;
            // 
            // rbPerspective
            // 
            rbPerspective.Location = new Point(10, 52);
            rbPerspective.Name = "rbPerspective";
            rbPerspective.Size = new Size(180, 25);
            rbPerspective.TabIndex = 1;
            rbPerspective.Text = "Перспективная";
            rbPerspective.CheckedChanged += rbProjection_CheckedChanged;
            // 
            // canvas
            // 
            canvas.BackColor = Color.White;
            canvas.Dock = DockStyle.Fill;
            canvas.Location = new Point(388, 0);
            canvas.Name = "canvas";
            canvas.Size = new Size(712, 875);
            canvas.TabIndex = 0;
            canvas.TabStop = false;
            canvas.Paint += canvas_Paint;
            canvas.Resize += canvas_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 875);
            Controls.Add(canvas);
            Controls.Add(panelLeft);
            Name = "Form1";
            Text = "ЛР12 — Текстурирование + Фонг";
            panelLeft.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabMain.PerformLayout();
            grpProjection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)canvas).EndInit();
            ResumeLayout(false);
        }

        private Panel panelLeft;
        private Label lblStatus;
        private TabControl tabControl;

        private TabPage tabMain;
        private Label lblShape;
        private ComboBox cmbShape;
        private Button btnLoad;
        private Button btnSave;
        private Label lblOp;
        private ComboBox cmbOp;
        private Label lblParams;
        private TextBox txtParams;
        private Button btnApply;
        private Button btnReset;
        private Button btnUndo;

        private Label lblLightPos;
        private TextBox txtLightPos;
        private Label lblLightColor;
        private TextBox txtLightColor;
        private Label lblObjectColor;
        private TextBox txtObjectColor;
        private Button btnApplyLight;

        private CheckBox chkPhong;
        private CheckBox chkTexture;

        private GroupBox grpProjection;
        private RadioButton rbAxonometric;
        private RadioButton rbPerspective;
        private PictureBox canvas;
    }
}