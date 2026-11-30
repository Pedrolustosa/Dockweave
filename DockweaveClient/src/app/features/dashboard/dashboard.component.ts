import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { ChartConfiguration } from 'chart.js';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../core/services/auth.service';
import { NotificationApiService } from '../../core/services/notification-api.service';
import { NotificationHubService } from '../../core/services/notification-hub.service';
import { ChartComponent } from '../../shared/components/chart/chart.component';
import { StatCardComponent } from '../../shared/components/stat-card/stat-card.component';

const Areas = ['Profile', 'Users', 'Roles', 'Location'];

@Component({
  selector: 'app-dashboard',
  imports: [TranslatePipe, DatePipe, StatCardComponent, ChartComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent {
  protected readonly auth = inject(AuthService);
  protected readonly hub = inject(NotificationHubService);
  private readonly api = inject(NotificationApiService);
  private readonly toastr = inject(ToastrService);
  private readonly translate = inject(TranslateService);
  private readonly lang = toSignal(this.translate.onLangChange, { initialValue: null });

  protected readonly permissionsChart = computed<ChartConfiguration>(() => {
    this.lang();
    const permissions = this.auth.user()?.permissions ?? [];
    return {
      type: 'doughnut',
      data: {
        labels: Areas.map((area) => this.translate.instant(`dashboard.areas.${area}`)),
        datasets: [
          {
            data: Areas.map((area) => permissions.filter((p) => p.startsWith(`${area}.`)).length),
            backgroundColor: ['#38bdf8', '#a78bfa', '#f472b6', '#34d399'],
            borderWidth: 0
          }
        ]
      },
      options: { maintainAspectRatio: false, plugins: { legend: { labels: { color: '#8fa0c0' } } } }
    };
  });

  protected readonly docksChart = computed<ChartConfiguration>(() => ({
    type: 'bar',
    data: {
      labels: ['D01', 'D02', 'D03', 'D04', 'D05', 'D06'],
      datasets: [{ data: [82, 64, 91, 47, 73, 58], backgroundColor: '#0ea5e9', borderRadius: 6 }]
    },
    options: {
      maintainAspectRatio: false,
      plugins: { legend: { display: false } },
      scales: {
        x: { ticks: { color: '#8fa0c0' }, grid: { display: false } },
        y: { ticks: { color: '#8fa0c0' }, grid: { color: '#243152' }, max: 100 }
      }
    }
  }));

  protected sendTest(): void {
    this.api.sendTest().subscribe({
      next: () => this.toastr.success(this.translate.instant('notifications.testSent'))
    });
  }
}
