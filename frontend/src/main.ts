import {Component,provideZonelessChangeDetection,signal} from '@angular/core';
import {bootstrapApplication} from '@angular/platform-browser';
import {provideRouter,RouterOutlet} from '@angular/router';
import {provideHttpClient} from '@angular/common/http';
import {routes} from './routes';
import {ApplicationView,PageView} from './page';

@Component({
 selector:'#root',
 imports:[RouterOutlet,ApplicationView],
 template:'<router-outlet (activate)="active.set($event)" /><app-view [current]="active()" />'
})
class InfraPulse {
 readonly active=signal<PageView|null>(null);
}
bootstrapApplication(InfraPulse,{providers:[provideZonelessChangeDetection(),provideRouter(routes),provideHttpClient()]});