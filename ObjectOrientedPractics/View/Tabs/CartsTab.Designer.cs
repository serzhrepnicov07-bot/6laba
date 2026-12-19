namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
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
            ItemsLabel = new Label();
            ItemsListBox = new ListBox();
            AddToCartButton = new Button();
            CustomerLabel = new Label();
            CustomerComboBox = new ComboBox();
            CartLabel = new Label();
            AmountTitleLabel = new Label();
            AmountLabel = new Label();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            ClearCartButton = new Button();
            CartListBox = new ListBox();
            DiscountsLabel = new Label();
            DiscountsCheckedListBox = new CheckedListBox();
            DiscountAmountLabel = new Label();
            Label = new Label();
            label3 = new Label();
            TotalLabel = new Label();
            SuspendLayout();
            // 
            // ItemsLabel
            // 
            ItemsLabel.AutoSize = true;
            ItemsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ItemsLabel.Location = new Point(3, 0);
            ItemsLabel.Name = "ItemsLabel";
            ItemsLabel.Size = new Size(39, 15);
            ItemsLabel.TabIndex = 0;
            ItemsLabel.Text = "Items";
            // 
            // ItemsListBox
            // 
            ItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.IntegralHeight = false;
            ItemsListBox.Location = new Point(3, 16);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(300, 535);
            ItemsListBox.TabIndex = 1;
            // 
            // AddToCartButton
            // 
            AddToCartButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AddToCartButton.Location = new Point(3, 557);
            AddToCartButton.Name = "AddToCartButton";
            AddToCartButton.Size = new Size(110, 40);
            AddToCartButton.TabIndex = 2;
            AddToCartButton.Text = "Add To Cart";
            AddToCartButton.UseVisualStyleBackColor = true;
            AddToCartButton.Click += AddToCartButton_Click;
            // 
            // CustomerLabel
            // 
            CustomerLabel.AutoSize = true;
            CustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomerLabel.Location = new Point(324, 19);
            CustomerLabel.Name = "CustomerLabel";
            CustomerLabel.Size = new Size(64, 15);
            CustomerLabel.TabIndex = 3;
            CustomerLabel.Text = "Customer:";
            // 
            // CustomerComboBox
            // 
            CustomerComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CustomerComboBox.FormattingEnabled = true;
            CustomerComboBox.Location = new Point(394, 16);
            CustomerComboBox.Name = "CustomerComboBox";
            CustomerComboBox.Size = new Size(403, 23);
            CustomerComboBox.TabIndex = 4;
            CustomerComboBox.SelectedIndexChanged += CustomerComboBox_SelectedIndexChanged;
            // 
            // CartLabel
            // 
            CartLabel.AutoSize = true;
            CartLabel.Location = new Point(324, 62);
            CartLabel.Name = "CartLabel";
            CartLabel.Size = new Size(32, 15);
            CartLabel.TabIndex = 5;
            CartLabel.Text = "Cart:";
            // 
            // AmountTitleLabel
            // 
            AmountTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountTitleLabel.AutoSize = true;
            AmountTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountTitleLabel.Location = new Point(742, 267);
            AmountTitleLabel.Name = "AmountTitleLabel";
            AmountTitleLabel.Size = new Size(55, 15);
            AmountTitleLabel.TabIndex = 7;
            AmountTitleLabel.Text = "Amount:";
            // 
            // AmountLabel
            // 
            AmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(709, 282);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(49, 24);
            AmountLabel.TabIndex = 8;
            AmountLabel.Text = "0,00";
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Location = new Point(324, 309);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(110, 40);
            CreateOrderButton.TabIndex = 9;
            CreateOrderButton.Text = "Create Order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            CreateOrderButton.Click += CreateOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RemoveItemButton.Location = new Point(571, 309);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(110, 40);
            RemoveItemButton.TabIndex = 10;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ClearCartButton.Location = new Point(687, 309);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(110, 40);
            ClearCartButton.TabIndex = 11;
            ClearCartButton.Text = "Clear Cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            ClearCartButton.Click += ClearCartButton_Click;
            // 
            // CartListBox
            // 
            CartListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CartListBox.FormattingEnabled = true;
            CartListBox.IntegralHeight = false;
            CartListBox.Location = new Point(324, 80);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(473, 184);
            CartListBox.TabIndex = 12;
            // 
            // DiscountsLabel
            // 
            DiscountsLabel.AutoSize = true;
            DiscountsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountsLabel.Location = new Point(324, 369);
            DiscountsLabel.Name = "DiscountsLabel";
            DiscountsLabel.Size = new Size(64, 15);
            DiscountsLabel.TabIndex = 13;
            DiscountsLabel.Text = "Discounts:";
            // 
            // DiscountsCheckedListBox
            // 
            DiscountsCheckedListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DiscountsCheckedListBox.FormattingEnabled = true;
            DiscountsCheckedListBox.Location = new Point(324, 387);
            DiscountsCheckedListBox.Name = "DiscountsCheckedListBox";
            DiscountsCheckedListBox.Size = new Size(228, 166);
            DiscountsCheckedListBox.TabIndex = 14;
            DiscountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck_1;
            // 
            // DiscountAmountLabel
            // 
            DiscountAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DiscountAmountLabel.AutoSize = true;
            DiscountAmountLabel.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountAmountLabel.Location = new Point(731, 418);
            DiscountAmountLabel.Name = "DiscountAmountLabel";
            DiscountAmountLabel.Size = new Size(49, 24);
            DiscountAmountLabel.TabIndex = 15;
            DiscountAmountLabel.Text = "0,00";
            // 
            // Label
            // 
            Label.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label.AutoSize = true;
            Label.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Label.Location = new Point(679, 403);
            Label.Name = "Label";
            Label.Size = new Size(118, 15);
            Label.TabIndex = 16;
            Label.Text = "Discount Ammount:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(751, 557);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 17;
            label3.Text = "TOTAL:";
            // 
            // TotalLabel
            // 
            TotalLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalLabel.Location = new Point(731, 572);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(49, 24);
            TotalLabel.TabIndex = 18;
            TotalLabel.Text = "0,00";
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TotalLabel);
            Controls.Add(label3);
            Controls.Add(Label);
            Controls.Add(DiscountAmountLabel);
            Controls.Add(DiscountsCheckedListBox);
            Controls.Add(DiscountsLabel);
            Controls.Add(CartListBox);
            Controls.Add(ClearCartButton);
            Controls.Add(RemoveItemButton);
            Controls.Add(CreateOrderButton);
            Controls.Add(AmountLabel);
            Controls.Add(AmountTitleLabel);
            Controls.Add(CartLabel);
            Controls.Add(CustomerComboBox);
            Controls.Add(CustomerLabel);
            Controls.Add(AddToCartButton);
            Controls.Add(ItemsListBox);
            Controls.Add(ItemsLabel);
            Name = "CartsTab";
            Size = new Size(800, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ItemsLabel;
        private ListBox ItemsListBox;
        private Button AddToCartButton;
        private Label CustomerLabel;
        private ComboBox CustomerComboBox;
        private Label CartLabel;
        private Label AmountTitleLabel;
        private Label AmountLabel;
        private Button CreateOrderButton;
        private Button RemoveItemButton;
        private Button ClearCartButton;
        private ListBox CartListBox;
        private Label DiscountsLabel;
        private CheckedListBox DiscountsCheckedListBox;
        private Label DiscountAmountLabel;
        private Label Label;
        private Label label3;
        private Label TotalLabel;
    }
}