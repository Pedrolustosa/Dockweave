import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { IconName, IconPaths } from '../../icons/icon-paths';

@Component({
  selector: 'app-icon',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './icon.component.html',
  styleUrl: './icon.component.scss'
})
export class IconComponent {
  readonly name = input.required<IconName>();
  readonly size = input('h-5 w-5');
  protected readonly paths = computed(() => IconPaths[this.name()] ?? []);
}
