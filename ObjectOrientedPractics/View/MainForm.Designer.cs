using ObjectOrientedPractics.View.Tabs;
using ObjectOrientedPractics.View.Controls;

namespace ObjectOrientedPractics
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            OrdersTabPage = new TabPage();
            ordersTab1 = new OrdersTab();
            CartsTabPage = new TabPage();
            cartsTab1 = new CartsTab();
            CustomerPage = new TabPage();
            customerTab1 = new CustomerTab();
            ItemPage = new TabPage();
            itemsTab1 = new ItemsTab();
            TabControl = new TabControl();
            OrdersTabPage.SuspendLayout();
            CartsTabPage.SuspendLayout();
            CustomerPage.SuspendLayout();
            ItemPage.SuspendLayout();
            TabControl.SuspendLayout();
            SuspendLayout();
            // 
            // OrdersTabPage
            // 
            OrdersTabPage.Controls.Add(ordersTab1);
            OrdersTabPage.Location = new Point(4, 24);
            OrdersTabPage.Name = "OrdersTabPage";
            OrdersTabPage.Size = new Size(913, 638);
            OrdersTabPage.TabIndex = 2;
            OrdersTabPage.Text = "Orders";
            OrdersTabPage.UseVisualStyleBackColor = true;
            // 
            // ordersTab1
            // 
            ordersTab1.AutoScroll = true;
            ordersTab1.Customers = null;
            ordersTab1.Dock = DockStyle.Fill;
            ordersTab1.Location = new Point(0, 0);
            ordersTab1.Name = "ordersTab1";
            ordersTab1.Size = new Size(913, 638);
            ordersTab1.TabIndex = 0;
            // 
            // CartsTabPage
            // 
            CartsTabPage.Controls.Add(cartsTab1);
            CartsTabPage.Location = new Point(4, 24);
            CartsTabPage.Name = "CartsTabPage";
            CartsTabPage.Padding = new Padding(3);
            CartsTabPage.Size = new Size(913, 638);
            CartsTabPage.TabIndex = 3;
            CartsTabPage.Text = "Carts";
            CartsTabPage.UseVisualStyleBackColor = true;
            // 
            // cartsTab1
            // 
            cartsTab1.Customers = null;
            cartsTab1.Dock = DockStyle.Fill;
            cartsTab1.Items = null;
            cartsTab1.Location = new Point(3, 3);
            cartsTab1.Name = "cartsTab1";
            cartsTab1.Size = new Size(907, 632);
            cartsTab1.TabIndex = 0;
            // 
            // CustomerPage
            // 
            CustomerPage.Controls.Add(customerTab1);
            CustomerPage.Location = new Point(4, 24);
            CustomerPage.Name = "CustomerPage";
            CustomerPage.Padding = new Padding(3);
            CustomerPage.Size = new Size(913, 638);
            CustomerPage.TabIndex = 1;
            CustomerPage.Text = "Customer";
            CustomerPage.UseVisualStyleBackColor = true;
            // 
            // customerTab1
            // 
            customerTab1.Dock = DockStyle.Fill;
            customerTab1.Location = new Point(3, 3);
            customerTab1.Name = "customerTab1";
            customerTab1.Size = new Size(907, 632);
            customerTab1.TabIndex = 0;
            // 
            // ItemPage
            // 
            ItemPage.Controls.Add(itemsTab1);
            ItemPage.Location = new Point(4, 24);
            ItemPage.Name = "ItemPage";
            ItemPage.Padding = new Padding(3);
            ItemPage.Size = new Size(913, 638);
            ItemPage.TabIndex = 0;
            ItemPage.Text = "Items";
            ItemPage.UseVisualStyleBackColor = true;
            // 
            // itemsTab1
            // 
            itemsTab1.BackColor = Color.White;
            itemsTab1.Dock = DockStyle.Fill;
            itemsTab1.Location = new Point(3, 3);
            itemsTab1.Name = "itemsTab1";
            itemsTab1.Size = new Size(907, 632);
            itemsTab1.TabIndex = 0;
            itemsTab1.Load += itemsTab1_Load;
            // 
            // TabControl
            // 
            TabControl.Controls.Add(ItemPage);
            TabControl.Controls.Add(CustomerPage);
            TabControl.Controls.Add(CartsTabPage);
            TabControl.Controls.Add(OrdersTabPage);
            TabControl.Dock = DockStyle.Fill;
            TabControl.Location = new Point(0, 0);
            TabControl.Name = "TabControl";
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(921, 666);
            TabControl.TabIndex = 0;
            TabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 666);
            Controls.Add(TabControl);
            Name = "MainForm";
            Text = "Object Oriented Practics";
            OrdersTabPage.ResumeLayout(false);
            CartsTabPage.ResumeLayout(false);
            CustomerPage.ResumeLayout(false);
            ItemPage.ResumeLayout(false);
            TabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabPage OrdersTabPage;
        private OrdersTab ordersTab1;
        private TabPage CartsTabPage;
        private CartsTab cartsTab1;
        private TabPage CustomerPage;
        private CustomerTab customerTab1;
        private TabPage ItemPage;
        private ItemsTab itemsTab1;
        private TabControl TabControl;
    }
}