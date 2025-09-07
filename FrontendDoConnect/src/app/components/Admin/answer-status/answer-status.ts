import { Component } from '@angular/core';
import { AdminService } from '../../../services/admin-service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-answer-status',
  standalone: false,
  templateUrl: './answer-status.html',
  styleUrl: './answer-status.css'
})
export class AnswerStatus {
  constructor(private adminService: AdminService, private router: Router) { }
  pendingAnswers: any[] = []
  selectedImage: string | null = null;

  ngOnInit() {
    this.getPendingAnswers()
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

  showLargeImage(imagePath: string) {
    this.selectedImage = imagePath;
  }

  // Function to close the modal
  closeModal() {
    this.selectedImage = null;
  }

  getPendingAnswers() {
    this.adminService.getPendingAnswers().subscribe({
      next: (data) => {
        this.pendingAnswers = data;
      },
      error: (err) => {
        console.error('Failed to load pending answers', err);
      }
    });
  }

  ApproveAnswer(id: number) {
    this.adminService.approveAnswer(id).subscribe({
      next: () => {
        this.getPendingAnswers();
      },
      error: (err) => {
        console.error('Failed to approve answer', err);
      }
    });
  }

  rejectAnswer(id: number) {
    this.adminService.rejectAnswer(id).subscribe({
      next: () => {
        this.getPendingAnswers();
      },
      error: (err) => {
        console.error('Failed to reject answer', err);
      }
    });
  }
}
