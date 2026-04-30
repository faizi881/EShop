import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule, provideClientHydration, withEventReplay } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { provideHttpClient, withFetch } from '@angular/common/http';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { LayoutModule } from './layout/layout-module';
import { ProductListComponent } from './products/product-list';
import { ProductDetailComponent } from './products/product-detail';
import { CartComponent } from './cart/cart';
import { CheckoutComponent } from './checkout/checkout';

@NgModule({
  declarations: [App],
  imports: [BrowserModule, AppRoutingModule, LayoutModule, FormsModule, ProductListComponent, ProductDetailComponent, CartComponent, CheckoutComponent],
  providers: [provideBrowserGlobalErrorListeners(), provideClientHydration(withEventReplay()), provideHttpClient(withFetch())],
  bootstrap: [App],
})
export class AppModule {}
