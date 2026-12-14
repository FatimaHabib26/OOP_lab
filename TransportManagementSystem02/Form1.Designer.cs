namespace TransportManagementSystem02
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
            busesGrid = new DataGridView();
            BusNumber = new TextBox();
            routeBox = new TextBox();
            totalSeatsBox = new TextBox();
            availableSeatsBox = new TextBox();
            statusCombo = new ComboBox();
            addBusBtn = new Button();
            refreshBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            updateBusBtn = new Button();
            deleteBusBtn = new Button();
            bookSeatBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)busesGrid).BeginInit();
            SuspendLayout();
            // 
            // busesGrid
            // 
            busesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            busesGrid.Location = new Point(412, 167);
            busesGrid.Name = "busesGrid";
            busesGrid.Size = new Size(240, 150);
            busesGrid.TabIndex = 0;
            busesGrid.CellClick += busesGrid_CellClick;
            // 
            // BusNumber
            // 
            BusNumber.Location = new Point(269, 40);
            BusNumber.Name = "BusNumber";
            BusNumber.Size = new Size(100, 23);
            BusNumber.TabIndex = 1;
            BusNumber.Click += addBusBtn_Click;
            // 
            // routeBox
            // 
            routeBox.Location = new Point(269, 79);
            routeBox.Name = "routeBox";
            routeBox.Size = new Size(100, 23);
            routeBox.TabIndex = 2;
            // 
            // totalSeatsBox
            // 
            totalSeatsBox.Location = new Point(269, 190);
            totalSeatsBox.Name = "totalSeatsBox";
            totalSeatsBox.Size = new Size(100, 23);
            totalSeatsBox.TabIndex = 3;
            // 
            // availableSeatsBox
            // 
            availableSeatsBox.Location = new Point(269, 133);
            availableSeatsBox.Name = "availableSeatsBox";
            availableSeatsBox.Size = new Size(100, 23);
            availableSeatsBox.TabIndex = 4;
            // 
            // statusCombo
            // 
            statusCombo.FormattingEnabled = true;
            statusCombo.Items.AddRange(new object[] { "Active", "Inactive", "Maintenance" });
            statusCombo.Location = new Point(564, 29);
            statusCombo.Name = "statusCombo";
            statusCombo.Size = new Size(121, 23);
            statusCombo.TabIndex = 5;
            // 
            // addBusBtn
            // 
            addBusBtn.Location = new Point(469, 74);
            addBusBtn.Name = "addBusBtn";
            addBusBtn.Size = new Size(75, 23);
            addBusBtn.TabIndex = 6;
            addBusBtn.Text = "Add Bus";
            addBusBtn.UseVisualStyleBackColor = true;
            addBusBtn.Click += addBusBtn_Click;
            // 
            // refreshBtn
            // 
            refreshBtn.Location = new Point(677, 146);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(75, 23);
            refreshBtn.TabIndex = 7;
            refreshBtn.Text = "Refresh";
            refreshBtn.UseVisualStyleBackColor = true;
            refreshBtn.Click += refreshBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(298, 40);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(184, 40);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 9;
            label2.Text = "BusNumber";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(197, 82);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 10;
            label3.Text = "Route";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(184, 198);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 11;
            label4.Text = "totalSeats";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(174, 141);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 12;
            label5.Text = "availableSeats";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(466, 32);
            label6.Name = "label6";
            label6.Size = new Size(78, 15);
            label6.TabIndex = 13;
            label6.Text = "statusCombo";
            // 
            // updateBusBtn
            // 
            updateBusBtn.Location = new Point(587, 78);
            updateBusBtn.Name = "updateBusBtn";
            updateBusBtn.Size = new Size(75, 23);
            updateBusBtn.TabIndex = 14;
            updateBusBtn.Text = "UpdateBus";
            updateBusBtn.UseVisualStyleBackColor = true;
            updateBusBtn.Click += updateBusBtn_Click;
            // 
            // deleteBusBtn
            // 
            deleteBusBtn.Location = new Point(469, 113);
            deleteBusBtn.Name = "deleteBusBtn";
            deleteBusBtn.Size = new Size(75, 23);
            deleteBusBtn.TabIndex = 15;
            deleteBusBtn.Text = "DeleteBus";
            deleteBusBtn.UseVisualStyleBackColor = true;
            deleteBusBtn.Click += deleteBusBtn_Click;
            // 
            // bookSeatBtn
            // 
            bookSeatBtn.Location = new Point(587, 113);
            bookSeatBtn.Name = "bookSeatBtn";
            bookSeatBtn.Size = new Size(75, 23);
            bookSeatBtn.TabIndex = 16;
            bookSeatBtn.Text = "BookSeat";
            bookSeatBtn.UseVisualStyleBackColor = true;
            bookSeatBtn.Click += bookSeatBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bookSeatBtn);
            Controls.Add(deleteBusBtn);
            Controls.Add(updateBusBtn);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(refreshBtn);
            Controls.Add(addBusBtn);
            Controls.Add(statusCombo);
            Controls.Add(availableSeatsBox);
            Controls.Add(totalSeatsBox);
            Controls.Add(routeBox);
            Controls.Add(BusNumber);
            Controls.Add(busesGrid);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)busesGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView busesGrid;
        private TextBox BusNumber;
        private TextBox routeBox;
        private TextBox totalSeatsBox;
        private TextBox availableSeatsBox;
        private ComboBox statusCombo;
        private Button addBusBtn;
        private Button refreshBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button updateBusBtn;
        private Button deleteBusBtn;
        private Button bookSeatBtn;
    }
}
