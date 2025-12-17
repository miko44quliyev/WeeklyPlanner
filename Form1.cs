namespace WeeklyPlanner
{
    public partial class Form1 : Form
    {
        private Dictionary<string, List<TaskItem>> tasksByDay = new Dictionary<string, List<TaskItem>>();
        public Form1()
        {
            InitializeComponent();
            tasksByDay["Monday"] = new List<TaskItem>();
            tasksByDay["Tuesday"] = new List<TaskItem>();
            tasksByDay["Wednesday"] = new List<TaskItem>();
            tasksByDay["Thursday"] = new List<TaskItem>();
            tasksByDay["Friday"] = new List<TaskItem>();
            tasksByDay["Saturday"] = new List<TaskItem>();
            tasksByDay["Sunday"] = new List<TaskItem>();
            RefreshTaskGrid("Monday");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string startText = mtxtStartTime.Text.Trim();
            string endText = mtxtEndTime.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool completed = chkCompleted.Checked;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TimeSpan.TryParseExact(startText, @"hh\:mm", null, out TimeSpan startTime) ||
                !TimeSpan.TryParseExact(endText, @"hh\:mm", null, out TimeSpan endTime))
            {
                MessageBox.Show("Please enter valid start and end times in HH:mm format (e.g., 14:30).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (endTime <= startTime)
            {
                MessageBox.Show("End time must be after start time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentDay = tabDays.SelectedTab.Text.Trim();

            var newTaskItem = new TaskItem
            {
                Title = title,
                StartTime = startTime,
                EndTime = endTime,
                Description = description,
                Completed = completed
            };

            if (IsOverlapping(currentDay, newTaskItem.StartTime, newTaskItem.EndTime))
            {
                MessageBox.Show("Task time overlaps with an existing task. Please choose a different time.", "Time Overlap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tasksByDay[currentDay].Add(newTaskItem);
            RefreshTaskGrid(currentDay);

            ClearInputFields();
        }


        private void RefreshTaskGrid(string day)
        {
            dgvTasks.Rows.Clear();

            if (tasksByDay.ContainsKey(day))
            {
                var sortedTasks = tasksByDay[day].OrderBy(t => t.StartTime).ToList();

                foreach (var task in sortedTasks)
                {
                    dgvTasks.Rows.Add(task.Title, task.DisplayTime, task.StatusText);
                }
            }

            dgvTasks.ClearSelection();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to update.", "Update Task", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIndex = dgvTasks.SelectedRows[0].Index;
            string currentDay = tabDays.SelectedTab.Text.Trim();

            if (!tasksByDay.ContainsKey(currentDay))
            {
                MessageBox.Show("Invalid day selected.");
                return;
            }

            var tasks = tasksByDay[currentDay];
            if (selectedIndex < 0 || selectedIndex >= tasks.Count)
            {
                MessageBox.Show("Selected task index is invalid.");
                return;
            }

            string title = txtTitle.Text.Trim();
            string startText = mtxtStartTime.Text.Trim();
            string endText = mtxtEndTime.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool completed = chkCompleted.Checked;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vaxtın HH:mm formatında yoxlanılması
            if (!TimeSpan.TryParseExact(startText, @"hh\:mm", null, out TimeSpan startTime) ||
                !TimeSpan.TryParseExact(endText, @"hh\:mm", null, out TimeSpan endTime))
            {
                MessageBox.Show("Please enter valid start and end times in HH:mm format (e.g., 14:30).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (endTime <= startTime)
            {
                MessageBox.Show("End time must be after start time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsOverlapping(currentDay, startTime, endTime, selectedIndex))
            {
                MessageBox.Show("Task time overlaps with an existing task. Please choose a different time.", "Time Overlap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var task = tasks[selectedIndex];
            task.Title = title;
            task.StartTime = startTime;
            task.EndTime = endTime;
            task.Description = description;
            task.Completed = completed;

            RefreshTaskGrid(currentDay);
            ClearInputFields();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.", "Delete Task", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete the selected task?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedIndex = dgvTasks.SelectedRows[0].Index;
                string currentDay = tabDays.SelectedTab.Text.Trim();

                if (!tasksByDay.ContainsKey(currentDay))
                {
                    MessageBox.Show("Invalid day selected.");
                    return;
                }

                var tasks = tasksByDay[currentDay];
                if (selectedIndex < 0 || selectedIndex >= tasks.Count)
                {
                    MessageBox.Show("Selected task index is invalid.");
                    return;
                }

                tasks.RemoveAt(selectedIndex);
                RefreshTaskGrid(currentDay);
                ClearInputFields();
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }



        private void DgvTasks_SelectionChanged(object sender, EventArgs e)
        {
            bool isSelected = dgvTasks.SelectedRows.Count > 0;
            btnDelete.Enabled = isSelected;
            btnUpdate.Enabled = isSelected;

            if (isSelected)
            {
                int idx = dgvTasks.SelectedRows[0].Index;
                string currentDay = tabDays.SelectedTab.Text.Trim();

                if (idx >= 0 && tasksByDay.ContainsKey(currentDay) && idx < tasksByDay[currentDay].Count)
                {
                    var task = tasksByDay[currentDay][idx];
                    txtTitle.Text = task.Title;

                    mtxtStartTime.Text = task.StartTime.ToString(@"hh\:mm");
                    mtxtEndTime.Text = task.EndTime.ToString(@"hh\:mm");

                    txtDescription.Text = task.Description;
                    chkCompleted.Checked = task.Completed;
                }
            }
            else
            {
                ClearInputFields();
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void TabDays_SelectedIndexChanged(object sender, EventArgs e)
        {
            string currentDay = tabDays.SelectedTab.Text.Trim();
            RefreshTaskGrid(currentDay);
            ClearInputFields();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }



        private void ClearInputFields()
        {
            txtTitle.Clear();
            mtxtStartTime.Clear();
            mtxtEndTime.Clear();
            txtDescription.Clear();
            chkCompleted.Checked = false;
        }

        private bool IsOverlapping(string day, TimeSpan newStart, TimeSpan newEnd, int? ignoreIndex = null)
        {
            if (!tasksByDay.ContainsKey(day)) return false;

            var tasks = tasksByDay[day];
            for (int index = 0; index < tasks.Count; index++)
            {
                var task = tasks[index];
                if (ignoreIndex.HasValue && ignoreIndex.Value == index) continue;

                if (newStart < task.EndTime && newEnd > task.StartTime)
                {
                    return true;
                }
            }
            return false;
        }

        
    }
}