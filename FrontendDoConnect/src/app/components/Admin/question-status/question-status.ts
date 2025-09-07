import { Component } from '@angular/core';
import { AdminService } from '../../../services/admin-service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-question-status',
  standalone: false,
  templateUrl: './question-status.html',
  styleUrl: './question-status.css'
})
export class QuestionStatus {

  pendingQuestion: any = []
  constructor(private adminService: AdminService, private router: Router) { }
  selectedImage: string | null = null;

  ngOnInit() {
    this.havePendingQuestions();
  }



  showLargeImage(imagePath: string) {
    this.selectedImage = imagePath;
  }
  isMenuOpen = false;

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }


  adminDashboard() {
    this.router.navigate(["/dashboard/admin"])
  }




  closeModal() {
    this.selectedImage = null;
  }

  havePendingQuestions() {
    this.adminService.getPendingQuestions().subscribe({
      next: (data) => {
        this.pendingQuestion = data;
      },
      error: (err) => {
        console.error('Failed to load pending questions', err);
      }
    });
  }

  approveQuestion(id: number) {
    this.adminService.approveQuestion(id).subscribe({
      next: () => {
        this.havePendingQuestions();
      },
      error: (err) => {
        console.error('Failed to approve question', err);
      }
    });
  }

  rejectQuestion(id: number) {
    this.adminService.rejectQuestion(id).subscribe({
      next: () => {
        this.havePendingQuestions();
      },
      error: (err) => {
        console.error('Failed to reject question', err);
      }
    });
  }


}
