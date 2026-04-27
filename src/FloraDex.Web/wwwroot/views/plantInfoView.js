import { loadingController, toastController } from '@ionic/core';
import { store } from '../store.js';

export default {
    name: "PlantInfoView",
    template: /*html*/`
     <ion-page>
       <ion-header>
        <ion-toolbar>
          <ion-buttons slot="start">
            <ion-menu-button></ion-menu-button>
          </ion-buttons>
          <ion-title>Plant Info</ion-title>
           <ion-buttons slot="end">
          </ion-buttons>
          <ion-progress-bar type="indeterminate" v-if="!plantInfo"></ion-progress-bar>
        </ion-toolbar>
      </ion-header>

      <ion-content>
        <div v-if="!plantInfo">

           <ion-card>
                <ion-card-header>
                    <ion-card-title>Info not available</ion-card-title>
                </ion-card-header>

                <ion-card-content>
                    <p>Start by scanning a plant.</p>
                </ion-card-content>
            </ion-card>
        </div>
        <div v-else>
        <ion-card>
            <ion-card-header>
                <ion-card-title>Picture</ion-card-title>
            </ion-card-header>
            <div v-if="getImageSource" class="image-container">
                <ion-img :src="getImageSource" class="scaled-image" />
            </div>
            <p v-else>N/A</p>
        </ion-card>
        <ion-card>
            <ion-card-header>
                <ion-card-subtitle>Identification</ion-card-subtitle>
                <ion-card-title>{{ plantInfo.plantName }}</ion-card-title>
            </ion-card-header>

            <ion-card-content>
                <p>{{ plantInfo.description }}</p>
            </ion-card-content>
        </ion-card>

            <ion-card>
                <ion-item lines="none">
                    <ion-icon name="leaf" slot="start" color="success"></ion-icon>
                    <ion-label>Care Instructions</ion-label>
                </ion-item>
                <ion-card-content>
                    {{ plantInfo.careInstructions }}
                </ion-card-content>
            </ion-card>

            <ion-card>
                <ion-button v-if="update" @click="updatePlantForUser">Update</ion-button>
                <ion-button v-else @click="savePlantToUser">Add</ion-button>
            </ion-card>
            </div>
</ion-content>
    </ion-page>
  `,
    setup() { },
    data() {
        return {
            store: store,
            update: false,
            id: null,
            plantInfo: null
        }
    },
    async mounted() {
        if (this.$route.params.id != null) {
            this.id = this.$route.params.id;
            this.update = true;

            // fetch from /plant/{id} endpoint and set plantInfo
            const response = await fetch(`/plant/${this.id}`);
            if (!response.ok) {
                this.plantInfo = null;

                  const alert = await toastController.create({
                    color: 'warning',
                    header: 'Missing info',
                    message: 'Could not find plant. Please try again.',
                    duration: 2000,
                    buttons: [{
                        text: 'Dismiss',
                        role: 'cancel'
                    }]
                });
                await alert.present();

                globalThis.history.back();
            } else {
                this.plantInfo = await response.json();
            }
        } else {
            this.plantInfo = this.store.plantInfo;
        }
    },
    methods: {
        async savePlantToUser() {
            if (!this.plantInfo || !this.plantInfo.plantName) {
                const alert = await toastController.create({
                    color: 'warning',
                    header: 'Missing Info',
                    duration: 2000,
                    message: 'Error: Plant information is missing',
                    buttons: [{
                        text: 'Dismiss',
                        role: 'cancel'
                    }]
                });
                await alert.present();

                return;
            }

            // 1. Show loading indicator
            const loading = await loadingController.create({
                message: 'Saving plant...',
                spinner: 'dots',
                duration: 2000 // Adjust duration if needed, or control via state
            });
            await loading.present();

            try {
                const formData = new FormData();
                // Add the text data
                formData.append('plantName', this.plantInfo.plantName);
                formData.append('description', this.plantInfo.description);
                formData.append('careInstructions', this.plantInfo.careInstructions);
                formData.append('language', this.store.currentLanguage.code);
                formData.append('userId', "test")
                // Add the actual file
                formData.append('image', this.store.plantInfo.ImageBlob, 'plant.jpg');

                const response = await fetch('/plant', {
                    method: 'POST',
                    body: formData // No Content-Type header needed; fetch sets it for FormData
                });

                if (!response.ok) {
                    throw new Error('Failed to save plant.');
                }
                // --- END API CALL ---

                let successToast = await toastController.create({
                    message: '✅ Plant successfully added to your collection!',
                    duration: 2000,
                    color: 'success',
                    buttons: [{ text: 'Dismiss', role: 'cancel' }]
                });
                successToast.present();

            } catch (error) {
                console.error('Save error:', error);
                let errorToast = await toastController.create({
                    message: `Error saving plant: ${error.message}`,
                    duration: 3000,
                    color: 'danger'
                });
                await errorToast.present();
            } finally {
                // 2. Hide loading indicator
                loading.dismiss();
            }
        },
        async updatePlantForUser() {
            if (!this.plantInfo || !this.id) {
                await toastController.create({
                    message: 'Error: Cannot find plant data or ID.',
                    duration: 1500,
                    color: 'danger'
                }).present();
                return;
            }

            // 1. Show loading indicator
            const loading = await loadingController.create({
                message: 'Updating plant...',
                spinner: 'dots',
                duration: 2000 // Adjust duration if needed, or control via state
            });
            await loading.present();

            try {
                // --- START API CALL ---
                // Replace this placeholder with your actual POST request (e.g., axios.post)
                const response = await fetch('/plant', {
                    method: 'PUT',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(this.plantInfo)
                });

                if (!response.ok) {
                    throw new Error('Failed to update plant.');
                }
                // --- END API CALL ---

                let successToast = await toastController.create({
                    message: '✅ Plant successfully updated!',
                    duration: 2000,
                    color: 'success',
                    buttons: [{ text: 'Dismiss', role: 'cancel' }]
                });
                successToast.present();

            } catch (error) {
                console.error('Update error:', error);
                let errorToast = await toastController.create({
                    message: `Error updating plant: ${error.message}`,
                    duration: 3000,
                    color: 'danger'
                });
                await errorToast.present();
            } finally {
                // 2. Hide loading indicator
                loading.dismiss();
            }
        }
    },
    computed: {
        getImageSource() {
            if (!this.plantInfo) return null;

            // If updating, use the URL from the database
            if (this.update && this.plantInfo.imageUrl) {
                return this.plantInfo.imageUrl;
            }

            // If creating (or if URL is missing), use the raw Image data (Base64)
            if (this.plantInfo.image) {
                return this.plantInfo.image
            }

            return null;
        }
    },
}