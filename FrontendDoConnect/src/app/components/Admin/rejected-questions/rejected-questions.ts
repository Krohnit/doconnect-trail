import { Component } from '@angular/core';
import { AdminService } from '../../../services/admin-service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-rejected-questions',
  standalone: false,
  templateUrl: './rejected-questions.html',
  styleUrl: './rejected-questions.css'
})
export class RejectedQuestions {
  rejectedQuestions: any = []
  selectedImage: string | null = null;

  constructor(private adminService: AdminService, private router: Router) { }
  ngOnInit() {
    this.haveRejectedQuestions()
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


  haveRejectedQuestions() {
    this.adminService.getRejectedQuestions().subscribe({
      next: (data) => {
        this.rejectedQuestions = data;
      },
      error: (err) => {
        console.error('Failed to load rejected questions', err);
      }
    });
  }

  showLargeImage(imagePath: string) {
    this.selectedImage = imagePath;
  }

  // Function to close the modal
  closeModal() {
    this.selectedImage = null;
  }



  approveQuestion(id: number) {
    this.adminService.approveQuestion(id).subscribe({
      next: () => {
        this.haveRejectedQuestions();
      },
      error: (err) => {
        console.error('Failed to approve question', err);
      }
    });
  }
}
