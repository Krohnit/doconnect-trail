import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { BehaviorSubject, Observable } from 'rxjs';

export interface Notification {
  type: string;
  message: string;
  questionId?: number;
  answerId?: number;
  username?: string;
  createdDate?: string;
  topic?: string;
}

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private hubConnection: HubConnection;
  private notificationsSubject = new BehaviorSubject<Notification[]>([]);
  public notifications$ = this.notificationsSubject.asObservable();

  constructor() {
    this.hubConnection = new HubConnectionBuilder()
      .withUrl('http://localhost:5122/notificationHub')
      .build();

    this.startConnection();
  }

  private startConnection() {
    this.hubConnection.start()
      .then(() => {
        console.log('SignalR connection started');
      })
      .catch(err => {
        console.error('Error starting SignalR connection:', err);
        // Retry connection after 5 seconds
        setTimeout(() => this.startConnection(), 5000);
      });

    // Listen for notifications
    this.hubConnection.on('ReceiveNotification', (notification: Notification) => {
      this.addNotification(notification);
    });
  }

  joinAdminGroup() {
    if (this.hubConnection.state === 'Connected') {
      this.hubConnection.invoke('JoinAdminGroup');
    }
  }

  leaveAdminGroup() {
    if (this.hubConnection.state === 'Connected') {
      this.hubConnection.invoke('LeaveAdminGroup');
    }
  }

  private addNotification(notification: Notification) {
    const currentNotifications = this.notificationsSubject.value;
    this.notificationsSubject.next([notification, ...currentNotifications]);
  }

  getNotifications(): Observable<Notification[]> {
    return this.notifications$;
  }

  clearNotifications() {
    this.notificationsSubject.next([]);
  }

  disconnect() {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}
