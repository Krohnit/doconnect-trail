import { Component } from '@angular/core';
import { AuthService } from '../../../services/auth-service';
import { Router } from '@angular/router';
import { AnswerService } from '../../../services/answer-service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { QuestionService } from '../../../services/question-service';

@Component({
  selector: 'app-user-dashboard',
  standalone: false,
  templateUrl: './user-dashboard.html',
  styleUrl: './user-dashboard.css'
})
export class UserDashboard {
  userName: string | null = '';
  role: string | null = '';
  email: string | null = '';




  askForm: FormGroup;
  selectedFiles: File[] = [];
  message = '';
  isMenuOpen = false;
  constructor(private fb: FormBuilder, private authservice: AuthService, private router: Router, private questionservice: QuestionService) {
    this.askForm = this.fb.group({
      title: ['', Validators.required],
      content: ['', Validators.required],
      topic: ['', Validators.required]
    });
  }
  onFileSelected(event: any) {
    this.selectedFiles = Array.from(event.target.files);
  }


  ngOnInit(): void {
    const userData = this.authservice.getTokenData();

    if (userData) {
      this.userName = userData.name;
      this.role = userData.role;
      this.email = userData.email;
    }

  }


  logout() {
    this.authservice.logout();
    this.router.navigate([""])
  }


  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }

  onSubmit() {
    if (this.askForm.invalid) {
      this.message = 'Please fill all fields!';
      return;
    }

    const questionData = {
      title: this.askForm.value.title,
      content: this.askForm.value.content,
      topic: this.askForm.value.topic,
      images: this.selectedFiles
    };

    this.questionservice.createQuestion(questionData).subscribe({
      next: (res) => {
        this.message = 'Question added successfully!';
        setTimeout(() => {
          this.message = ""
        }, 1500);

        this.askForm.reset();
        this.selectedFiles = [];
      },
      error: (err) => {
        console.error(err);
        this.message = 'Failed to submit question.';
      }
    });
  }
}
