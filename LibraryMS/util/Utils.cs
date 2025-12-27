using System;
using System.Windows.Forms;
using BCrypt.Net;

namespace LibraryMS.util {
    public class Utils {
        public void UncheckOthers(CheckBox selectedCheckBox, Control.ControlCollection controls) {
            foreach (Control control in controls) {
                if (control is CheckBox checkBox && checkBox != selectedCheckBox) {
                    checkBox.Checked = false;
                }
            }
        }

        public int FindIndexByValue(ComboBox comboBox, string value) {
            if (comboBox.DataSource == null || string.IsNullOrEmpty(comboBox.ValueMember))
                return -1;

            for (int i = 0; i < comboBox.Items.Count; i++) {
                var item = comboBox.Items[i];
                var prop = item.GetType().GetProperty(comboBox.ValueMember);
                if (prop != null) {
                    var val = prop.GetValue(item, null);
                    if (val != null && val.Equals(value))
                        return i;
                }
            }
            return -1; // không tìm thấy
        }

        public int GetComboBoxIntValue(ComboBox comboBox, int defaultValue = 0) {
            try {
                if (comboBox.SelectedValue != null && comboBox.SelectedValue != DBNull.Value) {
                    if (int.TryParse(comboBox.SelectedValue.ToString(), out int result)) {
                        return result;
                    }
                }
                return defaultValue;
            } catch (Exception) {
                return defaultValue;
            }
        }

        public string GetTextBoxValue(TextBox txt, string defaultValue = "") {
            if (!string.IsNullOrEmpty(txt.Text)) {
                return txt.Text.Trim();
            }
            return defaultValue;
        }

        public void Clear(Control parent) {
            foreach (Control c in parent.Controls) {
                if (c is TextBox) {
                    ((TextBox)c).Clear();
                } else if (c is RichTextBox) {
                    ((RichTextBox)c).Clear();
                } else if (c is DateTimePicker) {
                    ((DateTimePicker)c).Value = DateTime.Now;
                } else if (c is ComboBox) {
                    ((ComboBox)c).SelectedIndex = -1;
                } else if (c is CheckBox) { 
                    ((CheckBox)c).Checked = false;
                } else if (c.HasChildren) {
                    Clear(c);
                }
            }
        }

        public void SetComboBoxValue(ComboBox comboBox, object value) {
            if (comboBox.DataSource == null) {
                comboBox.SelectedIndex = -1;
                return;
            }

            if (value == null) {
                comboBox.SelectedIndex = -1;
                return;
            }

            // Gán trực tiếp SelectedValue
            comboBox.SelectedValue = value;

            // Nếu không match, thử fallback theo ValueMember
            if (comboBox.SelectedValue == null || !comboBox.SelectedValue.Equals(value)) {
                for (int i = 0; i < comboBox.Items.Count; i++) {
                    var item = comboBox.Items[i];
                    var propertyInfo = item.GetType().GetProperty(comboBox.ValueMember);

                    if (propertyInfo != null) {
                        var itemValue = propertyInfo.GetValue(item);
                        if (itemValue != null && itemValue.Equals(value)) {
                            comboBox.SelectedIndex = i;
                            return;
                        }
                    }
                }

                // Nếu vẫn không tìm thấy -> bỏ chọn
                comboBox.SelectedIndex = -1;
            }
        }


        public object GetDbValue<T>(T? value) where T : struct {
            return value ?? (object)DBNull.Value;
        }

        public string HashPasswordUtil(string password) {
            string hashPass = "";
            if (!string.IsNullOrEmpty(password)) {
                hashPass = BCrypt.Net.BCrypt.HashPassword(password);
            }
            return hashPass;
        }

    }
}
