import { Component } from '@angular/core';
import { AdminService } from '../../../services/admin-service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-rejected-answers',
  standalone: false,
  templateUrl: './rejected-answers.html',
  styleUrl: './rejected-answers.css'
})
export class RejectedAnswers {
  rejectedAnswers: any = []
  selectedImage: string | null = null;
  constructor(private adminService: AdminService, private router: Router) { }
  ngOnInit() {
    this.getRejectedAnswers()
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


  getRejectedAnswers() {
    this.adminService.getRejectedAnswers().subscribe({
      next: (data) => {
        this.rejectedAnswers = data;
      },
      error: (err) => {
        console.error('Failed to load rejected answers', err);
      }
    });
  }

  ApproveAnswer(id: number) {
    this.adminService.approveAnswer(id).subscribe({
      next: () => {
        this.getRejectedAnswers();
      },
      error: (err) => {
        console.error('Failed to approve answer', err);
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

}
