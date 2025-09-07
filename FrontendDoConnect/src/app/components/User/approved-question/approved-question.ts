import { Component } from '@angular/core';
import { QuestionService } from '../../../services/question-service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AnswerService } from '../../../services/answer-service';

@Component({
  selector: 'app-approved-question',
  standalone: false,
  templateUrl: './approved-question.html',
  styleUrl: './approved-question.css'
})
export class ApprovedQuestion {
  approvedQ: any[] = [];
  isMenuOpen = false;
  selectedImage: string | null = null;
  addAnswer!: FormGroup;
  selectedFiles: File[] = [];
  message = '';
  activeAnswerFormId: number | null = null;
  searchQuery = '';
  topics: string[] = [];
  selectedTopic = '';

  constructor(
    private questionService: QuestionService,
    private answerService: AnswerService,
    private fb: FormBuilder,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.getapprovedQuestions();
    this.getPopularTopics();

    this.addAnswer = this.fb.group({
      content: ['', Validators.required]
    });
  }


  getapprovedQuestions() {
    this.questionService.getQuestions(this.selectedTopic).subscribe({
      next: (data) => {
        this.approvedQ = data;
      },
      error: (err) => {
        console.error('Error fetching approved questions', err);
      }
    });
  }

  getPopularTopics() {
    this.questionService.getPopularTopics().subscribe({
      next: (data) => {
        this.topics = data;
      },
      error: (err) => {
        console.error('Error fetching topics', err);
      }
    });
  }
  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }

  showLargeImage(imagePath: string) {
    this.selectedImage = imagePath;
  }

  closeModal() {
    this.selectedImage = null;
  }

  giveAnswer(questionId: number) {
    this.activeAnswerFormId = questionId;
    this.addAnswer.reset(); // Clear form each time it's opened
    this.message = '';
  }

  onFileSelected(event: any) {
    this.selectedFiles = Array.from(event.target.files);
  }

  onSubmit(questionId: number) {
    if (this.addAnswer.invalid) {
      this.message = 'Please fill all required fields.';
      return;
    }

    const answerData = {
      questionId: questionId,
      content: this.addAnswer.value.content,
      images: this.selectedFiles
    };

    this.answerService.createAnswer(answerData).subscribe({
      next: () => {
        this.message = '✅ Answer submitted successfully! Awaiting admin approval.';
        this.addAnswer.reset();
        this.selectedFiles = [];
        this.activeAnswerFormId = null;
      },
      error: (err) => {
        console.error('Submission failed', err);
        this.message = '❌ Failed to submit answer. Please try again.';
      }
    });
  }

  Notfound: string = ""

  onSearchChange() {
    if (!this.searchQuery.trim()) {
      this.getapprovedQuestions(); 
      return;
    }
    this.questionService.searchQuestions(this.searchQuery, this.selectedTopic).subscribe({
      next: (data) => {
        this.approvedQ = data;
      },
      error: (err) => {
        console.error('Search failed', err);
        this.Notfound = "No questions found for your search.";
        setTimeout(() => {
          this.Notfound = "";
        }, 2000);
      }
    });
  }

  onTopicChange() {
    this.getapprovedQuestions();
  }

  likeQuestion(questionId: number) {
    this.questionService.likeQuestion(questionId).subscribe({
      next: () => {
        // Refresh the questions to update like count
        this.getapprovedQuestions();
      },
      error: (err) => {
        console.error('Failed to like question', err);
      }
    });
  }



}
