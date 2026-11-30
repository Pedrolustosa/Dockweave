import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { Permissions } from '../../core/constants/permissions';
import { AuthService } from '../../core/services/auth.service';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { IconComponent } from '../../shared/components/icon/icon.component';
import { IconName } from '../../shared/icons/icon-paths';
import { NavbarComponent } from '../navbar/navbar.component';

interface NavItem {
  path: string;
  label: string;
  icon: IconName;
  permission: string;
}

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, TranslatePipe, IconComponent, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './shell.component.html',
  styleUrl: './shell.component.scss'
})
export class ShellComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly hub = inject(NotificationHubService);
  protected readonly menuOpen = signal(false);

  private readonly catalog: NavItem[] = [
    { path: '/dashboard', label: 'nav.dashboard', icon: 'squares-2x2', permission: '' },
    { path: '/maps', label: 'nav.maps', icon: 'map', permission: Permissions.LocationView },
    { path: '/profile', label: 'nav.profile', icon: 'user-circle', permission: Permissions.ProfileView },
    { path: '/admin', label: 'nav.admin', icon: 'shield-check', permission: Permissions.UsersView }
  ];

  protected items(): NavItem[] {
    return this.catalog.filter((item) => !item.permission || this.auth.hasPermission(item.permission));
  }

  ngOnInit(): void {
    void this.hub.start();
  }
}
