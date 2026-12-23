import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { environment } from 'src/environments/environment';

@Injectable({
    providedIn: 'root'
})
export class AuthGuard implements CanActivate {
    constructor(private Router: Router) {}

    canActivate(): boolean {
        let token = localStorage.getItem(environment.Token);
        let userID = localStorage.getItem(environment.UserID);

        if (token && userID && token.length > 0 && userID !== '0') {
            return true;
        }

        this.Router.navigate(['/Homepage']);
        return false;
    }
}
