using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace IntegratedCollegeManagementSystem
{
	public class DatabaseHelper
	{
		// CHANGE THIS TO YOUR MYSQL CREDENTIALS
		private string _connectionString = "Server=localhost;Database=cybersecurity_chatbot;Uid=root;Pwd=;";

		public bool TestConnection()
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					return true;
				}
			}
			catch
			{
				return false;
			}
		}

		// ============ TASK METHODS ============

		public List<TaskItem> GetTasks()
		{
			var tasks = new List<TaskItem>();
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "SELECT * FROM tasks ORDER BY reminder_date ASC";
					using (var cmd = new MySqlCommand(query, conn))
					using (var reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							tasks.Add(new TaskItem
							{
								Id = reader.GetInt32("id"),
								Title = reader.GetString("title"),
								Description = reader.GetString("description"),
								ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder_date")) ?
									(DateTime?)null : reader.GetDateTime("reminder_date"),
								IsCompleted = reader.GetBoolean("is_completed"),
								CreatedAt = reader.GetDateTime("created_at")
							});
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Database error: {ex.Message}");
			}
			return tasks;
		}

		public bool AddTask(string title, string description, DateTime? reminderDate)
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "INSERT INTO tasks (title, description, reminder_date) VALUES (@title, @desc, @reminder)";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@title", title);
						cmd.Parameters.AddWithValue("@desc", description ?? "");
						cmd.Parameters.AddWithValue("@reminder", reminderDate ?? (object)DBNull.Value);
						return cmd.ExecuteNonQuery() > 0;
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"AddTask error: {ex.Message}");
				return false;
			}
		}

		public bool UpdateTaskStatus(int id, bool isCompleted)
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "UPDATE tasks SET is_completed = @completed WHERE id = @id";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@completed", isCompleted);
						cmd.Parameters.AddWithValue("@id", id);
						return cmd.ExecuteNonQuery() > 0;
					}
				}
			}
			catch { return false; }
		}

		public bool DeleteTask(int id)
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "DELETE FROM tasks WHERE id = @id";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@id", id);
						return cmd.ExecuteNonQuery() > 0;
					}
				}
			}
			catch { return false; }
		}

		public List<TaskItem> GetDueTasks()
		{
			var tasks = new List<TaskItem>();
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "SELECT * FROM tasks WHERE reminder_date <= NOW() AND is_completed = FALSE";
					using (var cmd = new MySqlCommand(query, conn))
					using (var reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							tasks.Add(new TaskItem
							{
								Id = reader.GetInt32("id"),
								Title = reader.GetString("title"),
								Description = reader.GetString("description"),
								ReminderDate = reader.GetDateTime("reminder_date"),
								IsCompleted = reader.GetBoolean("is_completed"),
								CreatedAt = reader.GetDateTime("created_at")
							});
						}
					}
				}
			}
			catch { }
			return tasks;
		}

		// ============ ACTIVITY LOG METHODS ============

		public void LogActivity(string action, string details)
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "INSERT INTO activity_log (action, details) VALUES (@action, @details)";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@action", action);
						cmd.Parameters.AddWithValue("@details", details);
						cmd.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"LogActivity error: {ex.Message}");
			}
		}

		public List<ActivityLogEntry> GetActivityLog(int limit = 50)
		{
			var entries = new List<ActivityLogEntry>();
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "SELECT * FROM activity_log ORDER BY timestamp DESC LIMIT @limit";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@limit", limit);
						using (var reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								entries.Add(new ActivityLogEntry
								{
									Id = reader.GetInt32("id"),
									Action = reader.GetString("action"),
									Details = reader.GetString("details"),
									Timestamp = reader.GetDateTime("timestamp")
								});
							}
						}
					}
				}
			}
			catch { }
			return entries;
		}

		public void ClearActivityLog()
		{
			try
			{
				using (var conn = new MySqlConnection(_connectionString))
				{
					conn.Open();
					string query = "DELETE FROM activity_log";
					using (var cmd = new MySqlCommand(query, conn))
					{
						cmd.ExecuteNonQuery();
					}
				}
			}
			catch { }
		}
	}

	// ============ DATA MODELS ============

	public class TaskItem
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public DateTime? ReminderDate { get; set; }
		public bool IsCompleted { get; set; }
		public DateTime CreatedAt { get; set; }

		public string ReminderDateDisplay => ReminderDate?.ToString("yyyy-MM-dd HH:mm") ?? "No reminder";
		public string StatusDisplay => IsCompleted ? "✅ Completed" : "⏳ Pending";
	}

	public class ActivityLogEntry
	{
		public int Id { get; set; }
		public string Action { get; set; }
		public string Details { get; set; }
		public DateTime Timestamp { get; set; }
		public string TimestampDisplay => Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
	}
}
