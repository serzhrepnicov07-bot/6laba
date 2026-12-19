namespace ObjectOrientedPractics.View.Tabs
{
    partial class ItemsTab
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            ItemsTabTableLayoutPanel = new TableLayoutPanel();
            ItemsPanel = new Panel();
            OrderByComboBox = new ComboBox();
            OrderByLabel = new Label();
            FindTextBox = new TextBox();
            FindLabel = new Label();
            ButtonTableLayoutPanel = new TableLayoutPanel();
            AddButton = new Button();
            RemoveButton = new Button();
            ItemsListBox = new ListBox();
            ItemsLabel = new Label();
            SelectedItemPanel = new Panel();
            CategoryLabel = new Label();
            CategoryComboBox = new ComboBox();
            DescriptionTextBox = new TextBox();
            DescriptionLabel = new Label();
            NameTextBox = new TextBox();
            NameLabel = new Label();
            CostLabel = new Label();
            IdLabel = new Label();
            CostTextBox = new TextBox();
            IdTextBox = new TextBox();
            SetectedCustomerLabel = new Label();
            ItemsTabTableLayoutPanel.SuspendLayout();
            ItemsPanel.SuspendLayout();
            ButtonTableLayoutPanel.SuspendLayout();
            SelectedItemPanel.SuspendLayout();
            SuspendLayout();
            // 
            // ItemsTabTableLayoutPanel
            // 
            ItemsTabTableLayoutPanel.ColumnCount = 2;
            ItemsTabTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            ItemsTabTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            ItemsTabTableLayoutPanel.Controls.Add(ItemsPanel, 0, 0);
            ItemsTabTableLayoutPanel.Controls.Add(SelectedItemPanel, 1, 0);
            ItemsTabTableLayoutPanel.Dock = DockStyle.Fill;
            ItemsTabTableLayoutPanel.Location = new Point(0, 0);
            ItemsTabTableLayoutPanel.Name = "ItemsTabTableLayoutPanel";
            ItemsTabTableLayoutPanel.RowCount = 1;
            ItemsTabTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ItemsTabTableLayoutPanel.Size = new Size(800, 600);
            ItemsTabTableLayoutPanel.TabIndex = 0;
            // 
            // ItemsPanel
            // 
            ItemsPanel.Controls.Add(OrderByComboBox);
            ItemsPanel.Controls.Add(OrderByLabel);
            ItemsPanel.Controls.Add(FindTextBox);
            ItemsPanel.Controls.Add(FindLabel);
            ItemsPanel.Controls.Add(ButtonTableLayoutPanel);
            ItemsPanel.Controls.Add(ItemsListBox);
            ItemsPanel.Controls.Add(ItemsLabel);
            ItemsPanel.Dock = DockStyle.Fill;
            ItemsPanel.Location = new Point(3, 3);
            ItemsPanel.Name = "ItemsPanel";
            ItemsPanel.Size = new Size(314, 594);
            ItemsPanel.TabIndex = 0;
            // 
            // OrderByComboBox
            // 
            OrderByComboBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrderByComboBox.FormattingEnabled = true;
            OrderByComboBox.Location = new Point(65, 515);
            OrderByComboBox.Name = "OrderByComboBox";
            OrderByComboBox.Size = new Size(246, 23);
            OrderByComboBox.TabIndex = 5;
            OrderByComboBox.SelectedIndexChanged += OrderByComboBox_SelectedIndexChanged;
            // 
            // OrderByLabel
            // 
            OrderByLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            OrderByLabel.AutoSize = true;
            OrderByLabel.Location = new Point(3, 518);
            OrderByLabel.Name = "OrderByLabel";
            OrderByLabel.Size = new Size(56, 15);
            OrderByLabel.TabIndex = 4;
            OrderByLabel.Text = "Order by:";
            // 
            // FindTextBox
            // 
            FindTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FindTextBox.Location = new Point(45, 28);
            FindTextBox.Name = "FindTextBox";
            FindTextBox.Size = new Size(266, 23);
            FindTextBox.TabIndex = 3;
            FindTextBox.TextChanged += FindTextBox_TextChanged;
            // 
            // FindLabel
            // 
            FindLabel.AutoSize = true;
            FindLabel.Location = new Point(6, 32);
            FindLabel.Name = "FindLabel";
            FindLabel.Size = new Size(33, 15);
            FindLabel.TabIndex = 2;
            FindLabel.Text = "Find:";
            // 
            // ButtonTableLayoutPanel
            // 
            ButtonTableLayoutPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ButtonTableLayoutPanel.ColumnCount = 3;
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.Controls.Add(AddButton, 0, 0);
            ButtonTableLayoutPanel.Controls.Add(RemoveButton, 1, 0);
            ButtonTableLayoutPanel.Location = new Point(3, 541);
            ButtonTableLayoutPanel.Name = "ButtonTableLayoutPanel";
            ButtonTableLayoutPanel.RowCount = 1;
            ButtonTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ButtonTableLayoutPanel.Size = new Size(308, 50);
            ButtonTableLayoutPanel.TabIndex = 1;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(96, 44);
            AddButton.TabIndex = 0;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(105, 3);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(96, 44);
            RemoveButton.TabIndex = 1;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // ItemsListBox
            // 
            ItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.IntegralHeight = false;
            ItemsListBox.Location = new Point(3, 57);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(308, 452);
            ItemsListBox.TabIndex = 0;
            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ItemsLabel.Location = new Point(6, 8);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(39, 15);
            ItemsLabel.TabIndex = 0;
            ItemsLabel.Text = "Items";
            // 
            // SelectedItemPanel
            // 
            SelectedItemPanel.BackColor = Color.White;
            SelectedItemPanel.Controls.Add(CategoryLabel);
            SelectedItemPanel.Controls.Add(CategoryComboBox);
            SelectedItemPanel.Controls.Add(DescriptionTextBox);
            SelectedItemPanel.Controls.Add(DescriptionLabel);
            SelectedItemPanel.Controls.Add(NameTextBox);
            SelectedItemPanel.Controls.Add(NameLabel);
            SelectedItemPanel.Controls.Add(CostLabel);
            SelectedItemPanel.Controls.Add(IdLabel);
            SelectedItemPanel.Controls.Add(CostTextBox);
            SelectedItemPanel.Controls.Add(IdTextBox);
            SelectedItemPanel.Controls.Add(SetectedCustomerLabel);
            SelectedItemPanel.Dock = DockStyle.Fill;
            SelectedItemPanel.Location = new Point(323, 3);
            SelectedItemPanel.Name = "SelectedItemPanel";
            SelectedItemPanel.Size = new Size(474, 594);
            SelectedItemPanel.TabIndex = 1;
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Location = new Point(3, 90);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(58, 15);
            CategoryLabel.TabIndex = 10;
            CategoryLabel.Text = "Category:";
            // 
            // CategoryComboBox
            // 
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Location = new Point(66, 87);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(165, 23);
            CategoryComboBox.TabIndex = 9;
            CategoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DescriptionTextBox.Location = new Point(3, 286);
            DescriptionTextBox.MaximumSize = new Size(800, 171);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(468, 171);
            DescriptionTextBox.TabIndex = 8;
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;
            // 
            // DescriptionLabel
            // 
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Location = new Point(3, 268);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.Size = new Size(70, 15);
            DescriptionLabel.TabIndex = 7;
            DescriptionLabel.Text = "Description:";
            // 
            // NameTextBox
            // 
            NameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            NameTextBox.Location = new Point(3, 142);
            NameTextBox.MaximumSize = new Size(800, 112);
            NameTextBox.Multiline = true;
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(468, 112);
            NameTextBox.TabIndex = 6;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            NameTextBox.Leave += NameTextBox_Leave;
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Location = new Point(3, 124);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(42, 15);
            NameLabel.TabIndex = 5;
            NameLabel.Text = "Name:";
            // 
            // CostLabel
            // 
            CostLabel.AutoSize = true;
            CostLabel.Location = new Point(3, 64);
            CostLabel.Name = "CostLabel";
            CostLabel.Size = new Size(34, 15);
            CostLabel.TabIndex = 4;
            CostLabel.Text = "Cost:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 32);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "ID:";
            // 
            // CostTextBox
            // 
            CostTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CostTextBox.Location = new Point(66, 58);
            CostTextBox.MaximumSize = new Size(600, 23);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(165, 23);
            CostTextBox.TabIndex = 2;
            CostTextBox.TextChanged += CostTextBox_TextChanged;
            // 
            // IdTextBox
            // 
            IdTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            IdTextBox.Location = new Point(66, 29);
            IdTextBox.MaximumSize = new Size(600, 23);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(165, 23);
            IdTextBox.TabIndex = 1;
            // 
            // SetectedCustomerLabel
            // 
            SetectedCustomerLabel.AutoSize = true;
            SetectedCustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SetectedCustomerLabel.Location = new Point(3, 8);
            SetectedCustomerLabel.Name = "SetectedCustomerLabel";
            SetectedCustomerLabel.Size = new Size(86, 15);
            SetectedCustomerLabel.TabIndex = 0;
            SetectedCustomerLabel.Text = "Selected Item";
            // 
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(ItemsTabTableLayoutPanel);
            Name = "ItemsTab";
            Size = new Size(800, 600);
            ItemsTabTableLayoutPanel.ResumeLayout(false);
            ItemsPanel.ResumeLayout(false);
            ItemsPanel.PerformLayout();
            ButtonTableLayoutPanel.ResumeLayout(false);
            SelectedItemPanel.ResumeLayout(false);
            SelectedItemPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel ItemsTabTableLayoutPanel;
        private Panel ItemsPanel;
        private Panel SelectedItemPanel;
        private Label ItemsLabel;
        private ListBox ItemsListBox;
        private TableLayoutPanel ButtonTableLayoutPanel;
        private Button AddButton;
        private Button RemoveButton;
        private Label SetectedCustomerLabel;
        private TextBox CostTextBox;
        private TextBox IdTextBox;
        private Label CostLabel;
        private Label IdLabel;
        private TextBox NameTextBox;
        private Label NameLabel;
        private Label DescriptionLabel;
        private TextBox DescriptionTextBox;
        private Label CategoryLabel;
        private ComboBox CategoryComboBox;
        private Label FindLabel;
        private TextBox FindTextBox;
        private ComboBox OrderByComboBox;
        private Label OrderByLabel;
    }
}
