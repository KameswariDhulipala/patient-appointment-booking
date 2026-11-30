import { Component } from '@angular/core';
import { LoginComponent } from './pages/login/login.component';

@Component({
  imports: [LoginComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
}