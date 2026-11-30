import { ChangeDetectionStrategy, Component, inject, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService } from '../../core/services/language.service';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { ThemeService } from '../../core/services/theme.service';
import { IconComponent } from '../../shared/components/icon/icon.component';

@Component({
  selector: 'app-navbar',
  imports: [TranslatePipe, IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent {
  protected readonly auth = inject(AuthService);
  protected readonly hub = inject(NotificationHubService);
  protected readonly language = inject(LanguageService);
  protected readonly theme = inject(ThemeService);
  readonly toggleMenu = output<void>();

  protected changeLanguage(event: Event): void {
    this.language.use((event.target as HTMLSelectElement).value);
  }

  protected logout(): void {
    void this.hub.stop();
    this.auth.logout();
  }
}
