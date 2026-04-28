import { supabase } from '../../Services/supabase.js'
import { toastController } from '@ionic/core';

export default {
    name: 'UpdatePassword',
    data() {
        return {
            password: '',
            confirmPassword: '',
            loading: false
        }
    },
    methods: {
        async showToast(message, color = 'primary') {
            const toast = await toastController.create({
                message: message,
                duration: 2000,
                color: color
            });
            await toast.present();
        },

        async update() {
            // 1. Basic Validation
            if (this.password !== this.confirmPassword) {
                return this.showToast("Passwords do not match!", "danger");
            }

            if (this.password.length < 6) {
                return this.showToast("Password must be at least 6 characters.", "warning");
            }

            this.loading = true;

            // 2. Supabase Update
            const { data, error } = await supabase.auth.updateUser({
                password: this.password
            });

            this.loading = false;

            if (error) {
                this.showToast(error.message, "danger");
            } else if (data) {
                await this.showToast("Password set successfully!", "success");
                // Redirect them away since they are now fully set up
                this.$router.push('/dashboard'); 
            }
        },
        goBack() {
            this.$router.back();
        }
    },
    template: /*html*/`
    <ion-page>
      <ion-header>
        <ion-toolbar>
          <ion-buttons slot="start">
            <ion-button @click="goBack">Back</ion-button>
          </ion-buttons>
          <ion-title>Set Your Password</ion-title>
        </ion-toolbar>
      </ion-header>
      <ion-content class="ion-padding"> 
        <ion-card>
          <ion-card-header>
            <ion-card-title>Finish Account Setup</ion-card-title>
            <ion-card-subtitle>Please choose a password to secure your account.</ion-card-subtitle>
          </ion-card-header>
          <ion-card-content>
            <ion-item>
              <ion-label position="stacked">New Password</ion-label>
              <ion-input 
                type="password" 
                v-model="password" 
                placeholder="Enter password"
              ></ion-input>
            </ion-item>

            <ion-item>
              <ion-label position="stacked">Confirm Password</ion-label>
              <ion-input 
                type="password" 
                v-model="confirmPassword" 
                placeholder="Repeat password"
              ></ion-input>
            </ion-item>

            <ion-button 
                expand="block" 
                class="ion-margin-top" 
                @click="update"
                :disabled="loading"
            >
              <ion-spinner v-if="loading" name="crescent"></ion-spinner>
              <span v-else>Save Password</span>
            </ion-button>
          </ion-card-content>
        </ion-card>
      </ion-content> 
    </ion-page>
  `
}