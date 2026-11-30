import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { IconName } from '../../icons/icon-paths';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-stat-card',
  imports: [IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './stat-card.component.html',
  styleUrl: './stat-card.component.scss'
})
export class StatCardComponent {
  readonly label = input.required<string>();
  readonly value = input.required<string | number>();
  readonly icon = input.required<IconName>();
}
