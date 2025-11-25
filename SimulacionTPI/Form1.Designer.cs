namespace SimulacionTPI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnSimular = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.numReplicaciones = new System.Windows.Forms.NumericUpDown();
            this.groupBoxResumen = new System.Windows.Forms.GroupBox();
            this.lblHoraCierre = new System.Windows.Forms.Label();
            this.lblMaxCola = new System.Windows.Forms.Label();
            this.lblPercentiles = new System.Windows.Forms.Label();
            this.lblMaxEspera = new System.Windows.Forms.Label();
            this.lblLq = new System.Windows.Forms.Label();
            this.lblWq = new System.Windows.Forms.Label();
            this.lblW = new System.Windows.Forms.Label();
            this.dgvTipos = new System.Windows.Forms.DataGridView();
            this.dgvPeriodos = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxConfig = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numLambda1 = new System.Windows.Forms.NumericUpDown();
            this.numLambda3 = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numLambda2 = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numCajas = new System.Windows.Forms.NumericUpDown();
            this.grpTiemposServicio = new System.Windows.Forms.GroupBox();
            this.numDesvCarro = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.numMediaCarro = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.numDesvExpress = new System.Windows.Forms.NumericUpDown();
            this.numMediaExpress = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.numDesvEst = new System.Windows.Forms.NumericUpDown();
            this.numMediaEst = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvUtilizacionCajas = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvCortesAnual = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.dgvCortesMensual = new System.Windows.Forms.DataGridView();
            this.label11 = new System.Windows.Forms.Label();
            this.dgvCortesSemanal = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.btnExportarPDF = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numReplicaciones)).BeginInit();
            this.groupBoxResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodos)).BeginInit();
            this.groupBoxConfig.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCajas)).BeginInit();
            this.grpTiemposServicio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvCarro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaCarro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvExpress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaExpress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvEst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaEst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilizacionCajas)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesAnual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesMensual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesSemanal)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSimular
            // 
            this.btnSimular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSimular.Location = new System.Drawing.Point(211, 21);
            this.btnSimular.Name = "btnSimular";
            this.btnSimular.Size = new System.Drawing.Size(273, 23);
            this.btnSimular.TabIndex = 0;
            this.btnSimular.Text = "Ejecutar Simulación";
            this.btnSimular.UseVisualStyleBackColor = true;
            this.btnSimular.Click += new System.EventHandler(this.btnSimular_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Número de dias:";
            // 
            // numReplicaciones
            // 
            this.numReplicaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.numReplicaciones.Location = new System.Drawing.Point(125, 21);
            this.numReplicaciones.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numReplicaciones.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numReplicaciones.Name = "numReplicaciones";
            this.numReplicaciones.Size = new System.Drawing.Size(80, 23);
            this.numReplicaciones.TabIndex = 2;
            this.numReplicaciones.Value = new decimal(new int[] {
            288,
            0,
            0,
            0});
            // 
            // groupBoxResumen
            // 
            this.groupBoxResumen.Controls.Add(this.lblHoraCierre);
            this.groupBoxResumen.Controls.Add(this.lblMaxCola);
            this.groupBoxResumen.Controls.Add(this.lblPercentiles);
            this.groupBoxResumen.Controls.Add(this.lblMaxEspera);
            this.groupBoxResumen.Controls.Add(this.lblLq);
            this.groupBoxResumen.Controls.Add(this.lblWq);
            this.groupBoxResumen.Controls.Add(this.lblW);
            this.groupBoxResumen.Location = new System.Drawing.Point(3, 244);
            this.groupBoxResumen.Name = "groupBoxResumen";
            this.groupBoxResumen.Size = new System.Drawing.Size(461, 220);
            this.groupBoxResumen.TabIndex = 3;
            this.groupBoxResumen.TabStop = false;
            this.groupBoxResumen.Text = "Resultados Globales";
            // 
            // lblHoraCierre
            // 
            this.lblHoraCierre.AutoSize = true;
            this.lblHoraCierre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoraCierre.ForeColor = System.Drawing.Color.DarkRed;
            this.lblHoraCierre.Location = new System.Drawing.Point(20, 174);
            this.lblHoraCierre.Name = "lblHoraCierre";
            this.lblHoraCierre.Size = new System.Drawing.Size(165, 13);
            this.lblHoraCierre.TabIndex = 9;
            this.lblHoraCierre.Text = "Hora de Cierre Promedio: ---";
            // 
            // lblMaxCola
            // 
            this.lblMaxCola.AutoSize = true;
            this.lblMaxCola.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblMaxCola.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMaxCola.Location = new System.Drawing.Point(20, 105);
            this.lblMaxCola.Name = "lblMaxCola";
            this.lblMaxCola.Size = new System.Drawing.Size(165, 13);
            this.lblMaxCola.TabIndex = 8;
            this.lblMaxCola.Text = "Cola Máxima Promedio: --- p";
            // 
            // lblPercentiles
            // 
            this.lblPercentiles.AutoSize = true;
            this.lblPercentiles.Location = new System.Drawing.Point(20, 151);
            this.lblPercentiles.Name = "lblPercentiles";
            this.lblPercentiles.Size = new System.Drawing.Size(211, 13);
            this.lblPercentiles.TabIndex = 7;
            this.lblPercentiles.Text = "Percentiles de Cola Wq (P50, P90, P95): ---";
            // 
            // lblMaxEspera
            // 
            this.lblMaxEspera.AutoSize = true;
            this.lblMaxEspera.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblMaxEspera.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMaxEspera.Location = new System.Drawing.Point(20, 128);
            this.lblMaxEspera.Name = "lblMaxEspera";
            this.lblMaxEspera.Size = new System.Drawing.Size(168, 13);
            this.lblMaxEspera.TabIndex = 3;
            this.lblMaxEspera.Text = "Espera Máxima Promedio: ---";
            // 
            // lblLq
            // 
            this.lblLq.AutoSize = true;
            this.lblLq.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblLq.Location = new System.Drawing.Point(20, 82);
            this.lblLq.Name = "lblLq";
            this.lblLq.Size = new System.Drawing.Size(199, 13);
            this.lblLq.TabIndex = 2;
            this.lblLq.Text = "Largo de Cola Promedio (Lq): --- p";
            // 
            // lblWq
            // 
            this.lblWq.AutoSize = true;
            this.lblWq.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblWq.ForeColor = System.Drawing.Color.Blue;
            this.lblWq.Location = new System.Drawing.Point(20, 59);
            this.lblWq.Name = "lblWq";
            this.lblWq.Size = new System.Drawing.Size(212, 13);
            this.lblWq.TabIndex = 1;
            this.lblWq.Text = "Tiempo en Cola Promedio (Wq): --- s";
            // 
            // lblW
            // 
            this.lblW.AutoSize = true;
            this.lblW.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblW.ForeColor = System.Drawing.Color.Blue;
            this.lblW.Location = new System.Drawing.Point(20, 36);
            this.lblW.Name = "lblW";
            this.lblW.Size = new System.Drawing.Size(224, 13);
            this.lblW.TabIndex = 0;
            this.lblW.Text = "Tiempo en Sistema Promedio (W): --- s";
            // 
            // dgvTipos
            // 
            this.dgvTipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTipos.Location = new System.Drawing.Point(473, 264);
            this.dgvTipos.Name = "dgvTipos";
            this.dgvTipos.ReadOnly = true;
            this.dgvTipos.Size = new System.Drawing.Size(340, 200);
            this.dgvTipos.TabIndex = 4;
            // 
            // dgvPeriodos
            // 
            this.dgvPeriodos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPeriodos.Location = new System.Drawing.Point(473, 21);
            this.dgvPeriodos.Name = "dgvPeriodos";
            this.dgvPeriodos.ReadOnly = true;
            this.dgvPeriodos.Size = new System.Drawing.Size(858, 217);
            this.dgvPeriodos.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(470, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Tiempo Promedio (W) por Tipo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(470, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Proyección (Día, Semana, Mes)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(0, 467);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(371, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Nota: Cálculos basados en 1 día de 14h. Semana = 6 días. Mes = 4 semanas.";
            // 
            // groupBoxConfig
            // 
            this.groupBoxConfig.Controls.Add(this.groupBox1);
            this.groupBoxConfig.Controls.Add(this.label5);
            this.groupBoxConfig.Controls.Add(this.numCajas);
            this.groupBoxConfig.Controls.Add(this.grpTiemposServicio);
            this.groupBoxConfig.Location = new System.Drawing.Point(3, 3);
            this.groupBoxConfig.Name = "groupBoxConfig";
            this.groupBoxConfig.Size = new System.Drawing.Size(461, 235);
            this.groupBoxConfig.TabIndex = 9;
            this.groupBoxConfig.TabStop = false;
            this.groupBoxConfig.Text = "Configuración del Escenario";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.numLambda1);
            this.groupBox1.Controls.Add(this.numLambda3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.numLambda2);
            this.groupBox1.Location = new System.Drawing.Point(23, 98);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(194, 120);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Config. Tasa de llegada λ(t)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "Tasa 12-15h (Clie/h):";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 91);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(107, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Tasa 15-22h (Clie/h):";
            // 
            // numLambda1
            // 
            this.numLambda1.Location = new System.Drawing.Point(116, 29);
            this.numLambda1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numLambda1.Name = "numLambda1";
            this.numLambda1.Size = new System.Drawing.Size(60, 20);
            this.numLambda1.TabIndex = 2;
            this.numLambda1.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            // 
            // numLambda3
            // 
            this.numLambda3.Location = new System.Drawing.Point(116, 89);
            this.numLambda3.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numLambda3.Name = "numLambda3";
            this.numLambda3.Size = new System.Drawing.Size(60, 20);
            this.numLambda3.TabIndex = 6;
            this.numLambda3.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Tasa 08-12h (Clie/h):";
            // 
            // numLambda2
            // 
            this.numLambda2.Location = new System.Drawing.Point(116, 59);
            this.numLambda2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numLambda2.Name = "numLambda2";
            this.numLambda2.Size = new System.Drawing.Size(60, 20);
            this.numLambda2.TabIndex = 4;
            this.numLambda2.Value = new decimal(new int[] {
            140,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(23, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Cantidad de Cajas:";
            // 
            // numCajas
            // 
            this.numCajas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCajas.Location = new System.Drawing.Point(23, 53);
            this.numCajas.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numCajas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCajas.Name = "numCajas";
            this.numCajas.Size = new System.Drawing.Size(80, 23);
            this.numCajas.TabIndex = 0;
            this.numCajas.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // grpTiemposServicio
            // 
            this.grpTiemposServicio.Controls.Add(this.numDesvCarro);
            this.grpTiemposServicio.Controls.Add(this.label13);
            this.grpTiemposServicio.Controls.Add(this.numMediaCarro);
            this.grpTiemposServicio.Controls.Add(this.label14);
            this.grpTiemposServicio.Controls.Add(this.numDesvExpress);
            this.grpTiemposServicio.Controls.Add(this.numMediaExpress);
            this.grpTiemposServicio.Controls.Add(this.label12);
            this.grpTiemposServicio.Controls.Add(this.numDesvEst);
            this.grpTiemposServicio.Controls.Add(this.numMediaEst);
            this.grpTiemposServicio.Location = new System.Drawing.Point(233, 98);
            this.grpTiemposServicio.Name = "grpTiemposServicio";
            this.grpTiemposServicio.Size = new System.Drawing.Size(205, 120);
            this.grpTiemposServicio.TabIndex = 11;
            this.grpTiemposServicio.TabStop = false;
            this.grpTiemposServicio.Text = "Config. Tiempos de Servicio (Normal)";
            // 
            // numDesvCarro
            // 
            this.numDesvCarro.Location = new System.Drawing.Point(140, 83);
            this.numDesvCarro.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDesvCarro.Name = "numDesvCarro";
            this.numDesvCarro.Size = new System.Drawing.Size(50, 20);
            this.numDesvCarro.TabIndex = 0;
            this.numDesvCarro.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(10, 25);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(58, 13);
            this.label13.TabIndex = 6;
            this.label13.Text = "Estd (μ/σ):";
            // 
            // numMediaCarro
            // 
            this.numMediaCarro.Location = new System.Drawing.Point(80, 83);
            this.numMediaCarro.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numMediaCarro.Name = "numMediaCarro";
            this.numMediaCarro.Size = new System.Drawing.Size(50, 20);
            this.numMediaCarro.TabIndex = 2;
            this.numMediaCarro.Value = new decimal(new int[] {
            600,
            0,
            0,
            0});
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(10, 85);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(62, 13);
            this.label14.TabIndex = 3;
            this.label14.Text = "Carro (μ/σ):";
            // 
            // numDesvExpress
            // 
            this.numDesvExpress.Location = new System.Drawing.Point(140, 53);
            this.numDesvExpress.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDesvExpress.Name = "numDesvExpress";
            this.numDesvExpress.Size = new System.Drawing.Size(50, 20);
            this.numDesvExpress.TabIndex = 4;
            this.numDesvExpress.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // numMediaExpress
            // 
            this.numMediaExpress.Location = new System.Drawing.Point(80, 53);
            this.numMediaExpress.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMediaExpress.Name = "numMediaExpress";
            this.numMediaExpress.Size = new System.Drawing.Size(50, 20);
            this.numMediaExpress.TabIndex = 6;
            this.numMediaExpress.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(10, 55);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(58, 13);
            this.label12.TabIndex = 7;
            this.label12.Text = "Expr (μ/σ):";
            // 
            // numDesvEst
            // 
            this.numDesvEst.Location = new System.Drawing.Point(140, 23);
            this.numDesvEst.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numDesvEst.Name = "numDesvEst";
            this.numDesvEst.Size = new System.Drawing.Size(50, 20);
            this.numDesvEst.TabIndex = 8;
            this.numDesvEst.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // numMediaEst
            // 
            this.numMediaEst.Location = new System.Drawing.Point(80, 23);
            this.numMediaEst.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMediaEst.Name = "numMediaEst";
            this.numMediaEst.Size = new System.Drawing.Size(50, 20);
            this.numMediaEst.TabIndex = 10;
            this.numMediaEst.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(819, 243);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(133, 15);
            this.label9.TabIndex = 11;
            this.label9.Text = "Utilización de cajas";
            // 
            // dgvUtilizacionCajas
            // 
            this.dgvUtilizacionCajas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUtilizacionCajas.Location = new System.Drawing.Point(822, 264);
            this.dgvUtilizacionCajas.Name = "dgvUtilizacionCajas";
            this.dgvUtilizacionCajas.ReadOnly = true;
            this.dgvUtilizacionCajas.Size = new System.Drawing.Size(509, 200);
            this.dgvUtilizacionCajas.TabIndex = 10;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(10, 25);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(100, 23);
            this.label15.TabIndex = 0;
            this.label15.Text = "Estd (μ/σ):";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1356, 515);
            this.tabControl1.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBoxConfig);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.dgvTipos);
            this.tabPage1.Controls.Add(this.dgvUtilizacionCajas);
            this.tabPage1.Controls.Add(this.groupBoxResumen);
            this.tabPage1.Controls.Add(this.dgvPeriodos);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1348, 489);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Resumen Global";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvCortesAnual);
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.dgvCortesMensual);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.dgvCortesSemanal);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1348, 489);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Histórico por cortes";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvCortesAnual
            // 
            this.dgvCortesAnual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCortesAnual.Location = new System.Drawing.Point(349, 266);
            this.dgvCortesAnual.Name = "dgvCortesAnual";
            this.dgvCortesAnual.ReadOnly = true;
            this.dgvCortesAnual.Size = new System.Drawing.Size(650, 217);
            this.dgvCortesAnual.TabIndex = 12;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(349, 248);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(207, 15);
            this.label16.TabIndex = 13;
            this.label16.Text = "Cortes Anuales (cada 288 días)";
            // 
            // dgvCortesMensual
            // 
            this.dgvCortesMensual.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCortesMensual.Location = new System.Drawing.Point(692, 22);
            this.dgvCortesMensual.Name = "dgvCortesMensual";
            this.dgvCortesMensual.ReadOnly = true;
            this.dgvCortesMensual.Size = new System.Drawing.Size(650, 217);
            this.dgvCortesMensual.TabIndex = 10;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(689, 4);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(218, 15);
            this.label11.TabIndex = 11;
            this.label11.Text = "Cortes Mensuales (cada 24 días)";
            // 
            // dgvCortesSemanal
            // 
            this.dgvCortesSemanal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCortesSemanal.Location = new System.Drawing.Point(7, 22);
            this.dgvCortesSemanal.Name = "dgvCortesSemanal";
            this.dgvCortesSemanal.ReadOnly = true;
            this.dgvCortesSemanal.Size = new System.Drawing.Size(650, 217);
            this.dgvCortesSemanal.TabIndex = 8;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(4, 4);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(212, 15);
            this.label10.TabIndex = 9;
            this.label10.Text = "Cortes Semanales (cada 6 días)";
            // 
            // btnExportarPDF
            // 
            this.btnExportarPDF.BackColor = System.Drawing.Color.DarkRed;
            this.btnExportarPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportarPDF.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExportarPDF.Location = new System.Drawing.Point(1091, 21);
            this.btnExportarPDF.Name = "btnExportarPDF";
            this.btnExportarPDF.Size = new System.Drawing.Size(273, 23);
            this.btnExportarPDF.TabIndex = 13;
            this.btnExportarPDF.Text = "Descargar PDF";
            this.btnExportarPDF.UseVisualStyleBackColor = false;
            this.btnExportarPDF.Click += new System.EventHandler(this.btnExportarPDF_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1380, 575);
            this.Controls.Add(this.btnExportarPDF);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.numReplicaciones);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSimular);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Simulador Supermercado";
            ((System.ComponentModel.ISupportInitialize)(this.numReplicaciones)).EndInit();
            this.groupBoxResumen.ResumeLayout(false);
            this.groupBoxResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodos)).EndInit();
            this.groupBoxConfig.ResumeLayout(false);
            this.groupBoxConfig.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLambda2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCajas)).EndInit();
            this.grpTiemposServicio.ResumeLayout(false);
            this.grpTiemposServicio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvCarro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaCarro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvExpress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaExpress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDesvEst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMediaEst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilizacionCajas)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesAnual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesMensual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCortesSemanal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnSimular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numReplicaciones;
        private System.Windows.Forms.GroupBox groupBoxResumen;
        private System.Windows.Forms.Label lblW;
        private System.Windows.Forms.Label lblWq;
        private System.Windows.Forms.Label lblLq;
        private System.Windows.Forms.Label lblMaxEspera;
        private System.Windows.Forms.DataGridView dgvTipos;
        private System.Windows.Forms.DataGridView dgvPeriodos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPercentiles;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxConfig;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numLambda3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numLambda2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numLambda1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numCajas;
        private System.Windows.Forms.Label lblMaxCola;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblHoraCierre;
        private System.Windows.Forms.DataGridView dgvUtilizacionCajas;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpTiemposServicio;
        private System.Windows.Forms.NumericUpDown numDesvCarro;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numMediaCarro;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numDesvExpress;
        private System.Windows.Forms.NumericUpDown numMediaExpress;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numDesvEst;
        private System.Windows.Forms.NumericUpDown numMediaEst;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvCortesAnual;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dgvCortesMensual;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DataGridView dgvCortesSemanal;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnExportarPDF;
    }
}