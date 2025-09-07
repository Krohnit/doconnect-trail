import { Component } from '@angular/core';
import { QuestionService } from '../../../services/question-service';
import { AnswerService } from '../../../services/answer-service';
import { AuthService } from '../../../services/auth-service';

@Component({
  selector: 'app-question-with-answer',
  standalone: false,
  templateUrl: './question-with-answer.html',
  styleUrl: './question-with-answer.css'
})
export class QuestionWithAnswer {

  questionsWithAnswers: any[] = [];
  isMenuOpen = false;
  selectedImage: string | null = null;
  isBackendImage: boolean = true;
  role: string | null = '';
  searchQuery = '';
  topics: string[] = [];
  selectedTopic = '';
  
  constructor(
    private questionService: QuestionService,
    private answerService: AnswerService, 
    private authservice: AuthService
  ) { }

  ngOnInit(): void {
    this.loadQuestions();
    this.getPopularTopics();

    var userData = this.authservice.getTokenData();
    if (userData) {
      this.role = userData.role;
    }
  }

  loadQuestions() {
    this.questionService.getQuestions(this.selectedTopic).subscribe({
      next: (data) => {
        this.questionsWithAnswers = data.map((q: any) => ({
          ...q,
          showAnswers: false,
          answers: []
        }));
      },
      error: (err) => {
        console.error('Failed to load questions', err);
      }
    });
  }

  getPopularTopics() {
    this.questionService.getPopularTopics().subscribe({
      next: (data) => {
        this.topics = data;
      },
      error: (err) => {
        console.error('Failed to load topics', err);
      }
    });
  }

  toggleAnswers(questionId: number) {
    const question = this.questionsWithAnswers.find(q => q.questionId === questionId);
    if (question) {
      if (!question.showAnswers && question.answers.length === 0) {
        this.loadAnswers(questionId);
      }
      question.showAnswers = !question.showAnswers;
    }
  }

  loadAnswers(questionId: number) {
    this.answerService.getAnswersByQuestion(questionId).subscribe({
      next: (data) => {
        const question = this.questionsWithAnswers.find(q => q.questionId === questionId);
        if (question) {
          question.answers = data;
        }
      },
      error: (err) => {
        console.error('Failed to load answers', err);
      }
    });
  }

  onSearchChange() {
    if (!this.searchQuery.trim()) {
      this.loadQuestions();
      return;
    }
    this.questionService.searchQuestions(this.searchQuery, this.selectedTopic).subscribe({
      next: (data) => {
        this.questionsWithAnswers = data.map((q: any) => ({
          ...q,
          showAnswers: false,
          answers: []
        }));
      },
      error: (err) => {
        console.error('Search failed', err);
      }
    });
  }

  onTopicChange() {
    this.loadQuestions();
  }

  likeQuestion(questionId: number) {
    this.questionService.likeQuestion(questionId).subscribe({
      next: () => {
        this.loadQuestions();
      },
      error: (err) => {
        console.error('Failed to like question', err);
      }
    });
  }

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }

  showLargeImage(imagePath: string | null) {
    if (imagePath) {
      this.selectedImage = 'http://localhost:5122/uploads/' + imagePath;
      this.isBackendImage = true;
    } else {
      this.selectedImage = '/download.jpeg'; // from public folder
      this.isBackendImage = false;
    }
  }

  closeModal() {
    this.selectedImage = null;
  }
}
