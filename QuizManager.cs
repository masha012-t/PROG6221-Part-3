using System;
using System.Collections.Generic;
using System.Linq;

namespace IntegratedCollegeManagementSystem
{
	public class QuizManager
	{
		private List<QuizQuestion> _questions;
		private int _currentQuestionIndex;
		private int _score;
		private bool _quizActive;
		private DatabaseHelper _dbHelper;

		public QuizManager()
		{
			_dbHelper = new DatabaseHelper();
			InitializeQuestions();
			_currentQuestionIndex = 0;
			_score = 0;
			_quizActive = false;
		}

		private void InitializeQuestions()
		{
			_questions = new List<QuizQuestion>
			{
				new QuizQuestion
				{
					Question = "What is the most secure type of password?",
					Options = new List<string> {
						"A simple word",
						"A mix of uppercase, lowercase, numbers, and symbols",
						"Your birthdate",
						"Your pet's name"
					},
					CorrectAnswerIndex = 1,
					Explanation = "Strong passwords use a combination of character types and are at least 12 characters long."
				},
				new QuizQuestion
				{
					Question = "What should you do if you receive a suspicious email with a link?",
					Options = new List<string> {
						"Click the link to see where it goes",
						"Reply asking if it's legitimate",
						"Don't click the link and report it as phishing",
						"Forward it to all your contacts"
					},
					CorrectAnswerIndex = 2,
					Explanation = "Never click suspicious links. Report phishing emails to your IT department or email provider."
				},
				new QuizQuestion
				{
					Question = "What is two-factor authentication (2FA)?",
					Options = new List<string> {
						"A type of password",
						"A second layer of security requiring a code or device",
						"A firewall setting",
						"An antivirus program"
					},
					CorrectAnswerIndex = 1,
					Explanation = "2FA adds an extra security layer by requiring a second form of verification, like a code from your phone."
				},
				new QuizQuestion
				{
					Question = "What is the best defense against ransomware?",
					Options = new List<string> {
						"Paying the ransom",
						"Regular data backups",
						"Ignoring it",
						"Turning off your computer"
					},
					CorrectAnswerIndex = 1,
					Explanation = "Regular backups ensure you can restore your data without paying the ransom."
				},
				new QuizQuestion
				{
					Question = "What is social engineering in cybersecurity?",
					Options = new List<string> {
						"Building social networks",
						"Manipulating people to reveal confidential information",
						"Software engineering",
						"Social media marketing"
					},
					CorrectAnswerIndex = 1,
					Explanation = "Social engineering exploits human psychology to gain unauthorized access."
				},
				new QuizQuestion
				{
					Question = "What does VPN stand for?",
					Options = new List<string> {
						"Very Private Network",
						"Virtual Private Network",
						"Verified Protocol Network",
						"Visual Processing Network"
					},
					CorrectAnswerIndex = 1,
					Explanation = "A VPN encrypts your internet connection, protecting your privacy on public networks."
				},
				new QuizQuestion
				{
					Question = "What is the best way to protect your online accounts?",
					Options = new List<string> {
						"Use the same password everywhere",
						"Use unique passwords and enable 2FA",
						"Write passwords on a sticky note",
						"Save passwords in your browser"
					},
					CorrectAnswerIndex = 1,
					Explanation = "Unique passwords and two-factor authentication provide the best protection against account compromise."
				}
			};
		}

		public bool IsQuizActive => _quizActive;

		public void StartQuiz()
		{
			_currentQuestionIndex = 0;
			_score = 0;
			_quizActive = true;
			ShuffleQuestions();

			// Log quiz start
			_dbHelper.LogActivity("Quiz Started", "User started a cybersecurity quiz");
		}

		private void ShuffleQuestions()
		{
			var random = new Random();
			_questions = _questions.OrderBy(q => random.Next()).ToList();
		}

		public QuizQuestion GetCurrentQuestion()
		{
			if (_currentQuestionIndex < _questions.Count)
				return _questions[_currentQuestionIndex];
			return null;
		}

		public string AnswerQuestion(int selectedIndex)
		{
			if (!_quizActive || _currentQuestionIndex >= _questions.Count)
				return "No active quiz.";

			var question = _questions[_currentQuestionIndex];
			bool isCorrect = selectedIndex == question.CorrectAnswerIndex;

			if (isCorrect)
			{
				_score++;
				_dbHelper.LogActivity("Quiz Answer", "Correct answer");
			}
			else
			{
				_dbHelper.LogActivity("Quiz Answer", "Incorrect answer");
			}

			string result = isCorrect ? "✅ Correct!" : "❌ Incorrect.";
			result += $"\n\n📝 Explanation: {question.Explanation}";

			_currentQuestionIndex++;

			if (_currentQuestionIndex >= _questions.Count)
			{
				_quizActive = false;
				_dbHelper.LogActivity("Quiz Completed", $"Score: {_score}/{_questions.Count}");

				result += $"\n\n🏁 **QUIZ COMPLETE!**";
				result += $"\n📊 Final Score: {_score}/{_questions.Count}";

				if (_score >= _questions.Count * 0.8)
					result += "\n🌟 Excellent! You're a cybersecurity expert!";
				else if (_score >= _questions.Count * 0.5)
					result += "\n📚 Good job! Keep learning about cybersecurity!";
				else
					result += "\n💪 Keep studying! Cybersecurity knowledge is important!";
			}

			return result;
		}

		public string GetProgress()
		{
			return $"📊 Question {_currentQuestionIndex + 1}/{_questions.Count} | Score: {_score}";
		}

		public string GetCurrentQuestionText()
		{
			var question = GetCurrentQuestion();
			if (question == null)
				return "No active question.";

			string text = $"📝 **{question.Question}**\n\n";
			for (int i = 0; i < question.Options.Count; i++)
			{
				text += $"  {i + 1}. {question.Options[i]}\n";
			}
			text += $"\n💡 Reply with the number of your answer (1-4)";
			return text;
		}

		public void EndQuiz()
		{
			_quizActive = false;
			_currentQuestionIndex = 0;
		}

		public string GetQuizSummary()
		{
			return $"🏁 Quiz completed! Final score: {_score}/{_questions.Count}";
		}
	}

	public class QuizQuestion
	{
		public string Question { get; set; }
		public List<string> Options { get; set; }
		public int CorrectAnswerIndex { get; set; }
		public string Explanation { get; set; }
	}
}