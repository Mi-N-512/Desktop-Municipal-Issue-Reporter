namespace PROG7312_POE
{
    partial class HomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            this.button1 = new System.Windows.Forms.Button();
            this.btn_local_events = new System.Windows.Forms.Button();
            this.btn_service_status = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btn_local_events
            // 
            this.btn_local_events.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btn_local_events, "btn_local_events");
            this.btn_local_events.Name = "btn_local_events";
            this.btn_local_events.UseVisualStyleBackColor = true;
            // 
            // btn_service_status
            // 
            this.btn_service_status.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btn_service_status, "btn_service_status");
            this.btn_service_status.Name = "btn_service_status";
            this.btn_service_status.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // HomePage
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_service_status);
            this.Controls.Add(this.btn_local_events);
            this.Controls.Add(this.button1);
            this.Name = "HomePage";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_local_events;
        private System.Windows.Forms.Button btn_service_status;
        private System.Windows.Forms.Label label1;
    }
}

