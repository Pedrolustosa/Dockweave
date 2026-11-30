import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { AllPermissions, Permissions } from '../../core/constants/permissions';
import { Role } from '../../core/models/role.model';
import { UserListItem } from '../../core/models/user-list-item.model';
import { AdminService } from '../../core/services/admin.service';
import { AuthService } from '../../core/services/auth.service';
import { SpinnerComponent } from '../../shared/components/spinner/spinner.component';

type AdminTab = 'users' | 'roles';

@Component({
  selector: 'app-admin',
  imports: [TranslatePipe, DatePipe, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.scss'
})
export class AdminComponent implements OnInit {
  private readonly admin = inject(AdminService);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  protected readonly auth = inject(AuthService);

  protected readonly permissions = AllPermissions;
  protected readonly tab = signal<AdminTab>('users');
  protected readonly loading = signal(true);
  protected readonly users = signal<UserListItem[]>([]);
  protected readonly roles = signal<Role[]>([]);
  private readonly edits = signal<Record<string, string[]>>({});

  protected readonly canViewRoles = computed(() => this.auth.hasPermission(Permissions.RolesView));
  protected readonly canUpdateUsers = computed(() => this.auth.hasPermission(Permissions.UsersUpdate));
  protected readonly canUpdateRoles = computed(() => this.auth.hasPermission(Permissions.RolesUpdate));

  ngOnInit(): void {
    this.admin.users().subscribe({
      next: (users) => {
        this.users.set(users);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
    if (this.canViewRoles()) {
      this.loadRoles();
    }
  }

  protected tabClass(tab: AdminTab): string {
    return this.tab() === tab ? 'border-brand text-brand' : 'border-transparent text-muted hover:text-ink';
  }

  protected toggleStatus(user: UserListItem): void {
    const next = user.status === 'Active' ? 'Inactive' : 'Active';
    this.admin.setStatus(user.id, next).subscribe({
      next: () => {
        this.users.update((list) => list.map((u) => (u.id === user.id ? { ...u, status: next } : u)));
        this.toastr.success(this.translate.instant('admin.users.updated'));
      }
    });
  }

  protected has(role: Role, permission: string): boolean {
    return this.current(role).includes(permission);
  }

  protected toggle(role: Role, permission: string): void {
    const current = this.current(role);
    const next = current.includes(permission) ? current.filter((p) => p !== permission) : [...current, permission];
    this.edits.update((edits) => ({ ...edits, [role.name]: next }));
  }

  protected dirty(role: Role): boolean {
    const edited = this.edits()[role.name];
    if (!edited) {
      return false;
    }
    return edited.length !== role.permissions.length || edited.some((p) => !role.permissions.includes(p));
  }

  protected saveRole(role: Role): void {
    this.admin.updateRole(role.name, this.current(role)).subscribe({
      next: (updated) => {
        this.roles.update((list) => list.map((r) => (r.name === updated.name ? updated : r)));
        this.edits.update((edits) => {
          const { [role.name]: _removed, ...rest } = edits;
          return rest;
        });
        this.toastr.success(this.translate.instant('admin.roles.saved'));
      }
    });
  }

  private current(role: Role): string[] {
    return this.edits()[role.name] ?? role.permissions;
  }

  private loadRoles(): void {
    this.admin.roles().subscribe({ next: (roles) => this.roles.set(roles) });
  }
}
