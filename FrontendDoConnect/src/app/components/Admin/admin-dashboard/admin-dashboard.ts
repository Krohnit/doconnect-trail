import { Component } from '@angular/core';
import { AuthService } from '../../../services/auth-service';
import { Router } from '@angular/router';
import { AdminService, DashboardStats } from '../../../services/admin-service';
import { NotificationService } from '../../../services/notification-service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {
  userName: string | null = '';
  role: string | null = '';
  email: string | null = '';
  stats: DashboardStats | null = null;
  notifications: any[] = [];

  constructor(
    private authservice: AuthService, 
    private adminService: AdminService,
    private notificationService: NotificationService
  ) { }

  ngOnInit(): void {
    const userData = this.authservice.getTokenData();

    if (userData) {
      this.userName = userData.name;
      this.role = userData.role;
      this.email = userData.email;
    }

    this.loadDashboardStats();
    this.setupNotifications();
  }
  isMenuOpen = false;

  toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  closeMenu() {
    this.isMenuOpen = false;
  }



  loadDashboardStats() {
    this.adminService.getDashboardStats().subscribe({
      next: (data) => {
        this.stats = data;
      },
      error: (err) => {
        console.error('Failed to load dashboard stats', err);
      }
    });
  }

  setupNotifications() {
    // Join admin group for notifications
    this.notificationService.joinAdminGroup();
    
    // Subscribe to notifications
    this.notificationService.getNotifications().subscribe(notifications => {
      this.notifications = notifications;
    });
  }

  logout() {
    this.notificationService.leaveAdminGroup();
    this.authservice.logout();
    this.router.navigate(['']);
  }
}
