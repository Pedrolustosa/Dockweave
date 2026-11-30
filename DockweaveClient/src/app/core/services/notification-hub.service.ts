import { Injectable, OnDestroy, computed, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { AppNotification } from '../models/app-notification.model';
import { HUB_URL } from './api-url';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class NotificationHubService implements OnDestroy {
  private readonly auth = inject(AuthService);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private connection: HubConnection | null = null;
  private readonly items = signal<AppNotification[]>([]);
  private readonly connectedState = signal(false);

  readonly notifications = this.items.asReadonly();
  readonly count = computed(() => this.items().length);
  readonly connected = this.connectedState.asReadonly();

  async start(): Promise<void> {
    if (this.connection && this.connection.state !== HubConnectionState.Disconnected) {
      return;
    }
    this.connection = new HubConnectionBuilder()
      .withUrl(HUB_URL, { accessTokenFactory: () => this.auth.token() ?? '' })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.None)
      .build();

    this.connection.on('notification', (notification: AppNotification) => this.receive(notification));
    this.connection.onclose(() => this.connectedState.set(false));
    this.connection.onreconnected(() => this.connectedState.set(true));

    try {
      await this.connection.start();
      this.connectedState.set(true);
    } catch {
      this.connectedState.set(false);
    }
  }

  async stop(): Promise<void> {
    const connection = this.connection;
    this.connection = null;
    this.connectedState.set(false);
    this.items.set([]);
    if (connection) {
      await connection.stop();
    }
  }

  ngOnDestroy(): void {
    void this.stop();
  }

  private receive(notification: AppNotification): void {
    this.items.update((list) => [notification, ...list].slice(0, 50));
    this.toastr.info(notification.message, notification.title || this.translate.instant('nav.notifications'));
  }
}
