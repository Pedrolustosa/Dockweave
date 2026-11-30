import { ChangeDetectionStrategy, Component, OnInit, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { AuthService } from '../../../core/services/auth.service';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { AuthLayoutComponent } from '../auth-layout.component';

type ConfirmState = 'working' | 'success' | 'failure';

@Component({
  selector: 'app-confirm-email',
  imports: [RouterLink, TranslatePipe, AuthLayoutComponent, SpinnerComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './confirm-email.component.html',
  styleUrl: './confirm-email.component.scss'
})
export class ConfirmEmailComponent implements OnInit {
  private readonly auth = inject(AuthService);
  readonly userId = input<string>();
  readonly token = input<string>();
  protected readonly state = signal<ConfirmState>('working');

  ngOnInit(): void {
    const userId = this.userId();
    const token = this.token();
    if (!userId || !token) {
      this.state.set('failure');
      return;
    }
    this.auth.confirmEmail(userId, token).subscribe({
      next: () => this.state.set('success'),
      error: () => this.state.set('failure')
    });
  }
}
