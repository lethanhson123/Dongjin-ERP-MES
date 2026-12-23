import { Component, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  selector: 'app-loading',
  templateUrl: './loading.component.html',
  styleUrls: ['./loading.component.css']
})
export class LoadingComponent implements OnInit {

  loadingURL: string = "assets/image/loading.gif";
  cssBackGround: any;
  cssDim: any;
  constructor(private sanitizer: DomSanitizer) {
    let windowHeight = Math.floor(window.innerHeight);
    let windowWidth = Math.floor(window.innerWidth);
    let top = (windowHeight - 200) / 2;
    let left = (windowWidth - 200) / 2;
    // Small centered spinner: no full-screen gray overlay, does not block
    // clicks or hide the page layout while data is loading.
    this.cssDim = 'z-index:2000; position:fixed; top:' + top + 'px;left:' + left + 'px; pointer-events:none;';
    this.cssDim = this.sanitizer.bypassSecurityTrustStyle(this.cssDim);
    this.cssBackGround = 'width:100%; height:100%; z-index:1000; background-color: transparent; position:fixed; top:0; left:0; text-align:center; pointer-events:none;';
    this.cssBackGround = this.sanitizer.bypassSecurityTrustStyle(this.cssBackGround);
  }

  ngOnInit(): void {
  }

}
