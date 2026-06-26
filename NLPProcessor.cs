using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace IntegratedCollegeManagementSystem
{
	public class NLPProcessor
	{
		private Dictionary<string, List<string>> _intentPatterns;
		private Dictionary<string, string> _intentResponses;

		public NLPProcessor()
		{
			InitializeIntentPatterns();
			InitializeIntentResponses();
		}

		private void InitializeIntentPatterns()
		{
			_intentPatterns = new Dictionary<string, List<string>>
			{
                // ===== TASK INTENTS =====
                { "add_task", new List<string> {
					@"add\s+(?:a\s+)?task",
					@"create\s+(?:a\s+)?task",
					@"new\s+tasks?",
					@"add\s+(?:a\s+)?reminder",
					@"set\s+(?:a\s+)?reminder",
					@"remind\s+me\s+to",
					@"I\s+need\s+to",
					@"please\s+add",
					@"save\s+(?:a\s+)?task",
					@"make\s+(?:a\s+)?task"
				}},
				{ "view_tasks", new List<string> {
					@"view\s+(?:my\s+)?tasks?",
					@"show\s+(?:my\s+)?tasks?",
					@"list\s+(?:my\s+)?tasks?",
					@"what\s+are\s+my\s+tasks?",
					@"tasks?",
					@"get\s+tasks?",
					@"display\s+tasks?"
				}},
				{ "complete_task", new List<string> {
					@"complete\s+(?:the\s+)?task",
					@"done",
					@"finish\s+(?:the\s+)?task",
					@"mark\s+as\s+done",
					@"task\s+complete",
					@"finished",
					@"completed\s+task"
				}},
				{ "delete_task", new List<string> {
					@"delete\s+(?:the\s+)?task",
					@"remove\s+(?:the\s+)?task",
					@"cancel\s+(?:the\s+)?task",
					@"discard",
					@"delete\s+task"
				}},

                // ===== QUIZ INTENTS =====
                { "start_quiz", new List<string> {
					@"start\s+(?:a\s+)?quiz",
					@"take\s+(?:a\s+)?quiz",
					@"quiz",
					@"test\s+me",
					@"cybersecurity\s+quiz",
					@"play\s+(?:a\s+)?quiz",
					@"begin\s+quiz",
					@"let's\s+quiz"
				}},

                // ===== LOG INTENTS =====
                { "view_log", new List<string> {
					@"view\s+(?:the\s+)?log",
					@"show\s+(?:the\s+)?activity\s+log",
					@"activity\s+log",
					@"what\s+have\s+you\s+done",
					@"history",
					@"show\s+log",
					@"display\s+log"
				}},
				{ "clear_log", new List<string> {
					@"clear\s+(?:the\s+)?log",
					@"reset\s+(?:the\s+)?log",
					@"delete\s+(?:the\s+)?activity",
					@"clear\s+history",
					@"empty\s+log"
				}},

                // ===== HELP INTENT =====
                { "help", new List<string> {
					@"help",
					@"what\s+can\s+you\s+do",
					@"commands",
					@"available\s+commands",
					@"how\s+to\s+use",
					@"guide",
					@"options"
				}}
			};
		}

		private void InitializeIntentResponses()
		{
			_intentResponses = new Dictionary<string, string>
			{
				{ "add_task", "📝 I'll help you add a task. What task would you like to add?" },
				{ "view_tasks", "📋 Here are your current tasks:" },
				{ "complete_task", "✅ Which task would you like to mark as completed?" },
				{ "delete_task", "🗑️ Which task would you like to delete?" },
				{ "start_quiz", "🎯 Let's start a cybersecurity quiz! I'll test your knowledge." },
				{ "view_log", "📊 Here's your activity log:" },
				{ "clear_log", "🧹 I'll clear your activity log." },
				{ "help", GetHelpMessage() }
			};
		}

		public string DetectIntent(string userInput)
		{
			if (string.IsNullOrEmpty(userInput))
				return "unknown";

			userInput = userInput.ToLower().Trim();

			foreach (var intent in _intentPatterns)
			{
				foreach (var pattern in intent.Value)
				{
					if (Regex.IsMatch(userInput, pattern, RegexOptions.IgnoreCase))
					{
						return intent.Key;
					}
				}
			}

			return "unknown";
		}

		public string GetIntentResponse(string intent)
		{
			return _intentResponses.ContainsKey(intent) ? _intentResponses[intent] : "I'm not sure how to help with that.";
		}

		public string ExtractTaskDescription(string userInput)
		{
			var patterns = new List<string>
			{
				@"(?:to\s+)(.+?)(?:\s+in\s+\d+\s+days?|$)",
				@"(?:task\s+)(.+?)(?:\s+with\s+reminder|$)",
				@"(?:about\s+)(.+?)(?:\s+reminder|$)",
				@"^(?:I\s+need\s+to\s+)(.+?)(?:\s+in\s+\d+\s+days?|$)",
				@"(?:add\s+tasks?\s*:?\s*)(.+?)(?:\s+with\s+reminder|$)",
				@"(?:remind\s+me\s+to\s+)(.+?)(?:\s+in\s+\d+\s+days?|$)"
			};

			foreach (var pattern in patterns)
			{
				var match = Regex.Match(userInput, pattern, RegexOptions.IgnoreCase);
				if (match.Success && match.Groups.Count > 1)
				{
					string result = match.Groups[1].Value.Trim();
					if (!string.IsNullOrEmpty(result) && result.Length > 2)
						return result;
				}
			}

			// If no pattern matches, return the whole input (cleaned)
			var cleaned = Regex.Replace(userInput, @"^(add task|create task|new task|remind me to|i need to)\s*", "", RegexOptions.IgnoreCase);
			return cleaned.Trim();
		}

		public int? ExtractReminderDays(string userInput)
		{
			var match = Regex.Match(userInput, @"in\s+(\d+)\s+days?");
			if (match.Success && match.Groups.Count > 1)
				return int.Parse(match.Groups[1].Value);

			match = Regex.Match(userInput, @"in\s+(\d+)\s+day");
			if (match.Success && match.Groups.Count > 1)
				return int.Parse(match.Groups[1].Value);

			return null;
		}

		public int? ExtractTaskNumber(string userInput)
		{
			var match = Regex.Match(userInput, @"(?:task\s*)?(\d+)");
			if (match.Success && match.Groups.Count > 1)
				return int.Parse(match.Groups[1].Value);
			return null;
		}

		public bool IsConfirmation(string userInput)
		{
			userInput = userInput.ToLower().Trim();
			return userInput == "yes" || userInput == "yeah" || userInput == "yep" ||
				   userInput == "ok" || userInput == "okay" || userInput == "sure" ||
				   userInput == "confirm" || userInput == "do it" ||
				   userInput == "y" || userInput == "yea";
		}

		public bool IsDenial(string userInput)
		{
			userInput = userInput.ToLower().Trim();
			return userInput == "no" || userInput == "nope" || userInput == "nah" ||
				   userInput == "cancel" || userInput == "never mind" ||
				   userInput == "n" || userInput == "no thanks";
		}

		public bool IsAnswerNumber(string userInput)
		{
			return Regex.IsMatch(userInput, @"^[1-4]$");
		}

		private string GetHelpMessage()
		{
			return @"🔐 **CYBERSECURITY ASSISTANT - HELP GUIDE**

📌 **TASK MANAGEMENT**
• Add task: [description] - Add a new task
  Example: 'Add task: Enable 2FA'
• View tasks - See all your tasks
• Complete task [number] - Mark a task as done
  Example: 'Complete task 1'
• Delete task [number] - Remove a task
  Example: 'Delete task 1'

🎯 **QUIZ**
• Start quiz - Begin a cybersecurity quiz
• [number] - Answer quiz question (1-4)

📋 **ACTIVITY LOG**
• View log - See all activities
• Clear log - Clear activity history

💬 **OTHER COMMANDS**
• Help - Show this guide
• [topic] - Ask about cybersecurity topics
• Tell me more - Follow-up questions
• My name is [name] - Set your name

🔍 **I can detect your mood and adjust responses accordingly!**";
		}
	}
}