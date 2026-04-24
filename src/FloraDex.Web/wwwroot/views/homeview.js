import { loadingController, toastController } from '@ionic/core';
import { store } from '../store.js';

export default {
    template: /*html*/`
     <ion-page>
       <ion-header>
        <ion-toolbar>
          <ion-buttons slot="start">
            <ion-menu-button></ion-menu-button>
          </ion-buttons>
          <ion-title>FloraDex Scanner</ion-title>
           <ion-buttons slot="end">
            <ion-button>
              <ion-icon slot="icon-only" name="refresh-outline"></ion-icon>
            </ion-button>
          </ion-buttons>
        </ion-toolbar>
      </ion-header>

      <ion-content> 
      <div class="homeview-select-wrapper">
        <ion-select label="Camera" placeholder="Camera" v-model="selectedCamera" @ionChange="selectCamera" class="homeview-select">
            <ion-select-option v-for="device in devices" :key="device.deviceId" :value="device.deviceId">
                {{ device.label }}
            </ion-select-option>
        </ion-select>
      </div>

        <div class="video-wrapper">
        <video ref="video" autoplay playsinline></video>
      </div>

      <ion-fab vertical="bottom" horizontal="center" slot="fixed">
        <ion-fab-button color="light" @click="capture">
          <ion-icon name="camera-outline"></ion-icon>
        </ion-fab-button>
      </ion-fab>
      
     <canvas ref="canvas" style="display: none;"></canvas>
</ion-content> 
    </ion-page>
  `,
    setup() { },
    data() {
        return {
            video: null,
            canvas: null,
            stream: null,
            devices: [],
            selectedCamera: null,
            store: store,
        }
    },
    async mounted() {
        try {
            const constraints = {
                audio: false, // Explicitly disable audio if not needed
                video: {
                    facingMode: { ideal: "environment" },
                    // Optional: Helps ensure better quality for plant identification
                    width: { ideal: 1920 },
                    height: { ideal: 1080 }
                }
            };

            const stream = await navigator.mediaDevices.getUserMedia(constraints);

            if (stream != null) {
                this.$refs.video.srcObject = stream;
            } else {
                const alert = await toastController.create({
                    header: 'Camera Error',
                    message: 'Could not find default camera. Please choose from the list.',
                    buttons: [{
                        text: 'Dismiss',
                        role: 'cancel'
                    }]
                });
                await alert.present();
                return;
            }

            const devices = await navigator.mediaDevices.enumerateDevices();

            const cameras = devices.filter(device => device.kind === 'videoinput');

            this.devices = cameras;
        } catch (err) {
            const alert = await toastController.create({
                header: 'Camera Error',
                message: 'Please enable camera permissions to use FloraDex.',
                buttons: [{
                    text: 'Dismiss',
                    role: 'cancel'
                }]
            });
            await alert.present();
            console.log(err)
        }
    },
    methods: {
        async selectCamera(event) {
            const deviceId = event.detail.value;

            let userMedia = await navigator.mediaDevices.getUserMedia({ video: { deviceId: deviceId }, audio: false });

            this.$refs.video.srcObject = userMedia;
        },
        async capture() {
            if (!this.$refs.video || !this.$refs.canvas) return;

            const loader = await loadingController.create({ message: 'Identifying...' });
            await loader.present();

            try {
                const context = this.$refs.canvas.getContext('2d');
                this.$refs.canvas.width = this.$refs.video.videoWidth;
                this.$refs.canvas.height = this.$refs.video.videoHeight;
                context?.drawImage(this.$refs.video, 0, 0);

                this.$refs.canvas.toBlob(async (blob) => {
                    if (blob) {
                        await this.sendToBackend(blob);
                    }
                    loader.dismiss();
                }, 'image/jpeg', 0.8);
            } catch (error) {
                const toast = await toastController.create({
                    message: 'Failed to capture image. Please try again.',
                    duration: 3000,
                    color: 'danger'
                });
                await toast.present();
                console.error("Capture error:", error);
                loader.dismiss();
            }
        },
        async sendToBackend(imageBlob) {
            new Compressor(imageBlob, {
                quality: 0.6,

                // The compression process is asynchronous,
                // which means you have to access the `result` in the `success` hook function.
                async success(result) {
                    const formData = new FormData();
                    formData.append('file', result, 'plant.jpg');
                    formData.append('language', store.currentLanguage.code);

                    try {
                        let baseUrl = location.origin;
                        const response = await fetch(`${baseUrl}/analyzeplant`, {
                            method: 'POST',
                            // If using Supabase, pass the token:
                            // headers: { 'Authorization': `Bearer ${token}` },
                            body: formData
                        });

                        if (!response.ok) {
                            throw response;
                        }

                        const data = await response.json();

                        if (data.isPlant === false) {
                            const toast = await toastController.create({
                                message: 'No plant detected. Please try again.',
                                duration: 3000,
                                color: 'warning',
                                buttons: [{
                                    text: 'Dismiss',
                                    role: 'cancel'
                                }]
                            });
                            await toast.present();
                            return;
                        }

                        store.plantInfo = data;
                        this.$router.push('/plantinfo');
                    } catch (error) {
                        if (error.status === 503) {
                            const toast = await toastController.create({
                                message: 'AI service is currently overloaded. Please try again later.',
                                duration: 3000,
                                color: 'warning',
                                buttons: [{
                                    text: 'Dismiss',
                                    role: 'cancel'
                                }]
                            });
                            await toast.present();
                        } else if (error.status === 502) {
                            const toast = await toastController.create({
                                message: 'No response from AI service. Please try again.',
                                duration: 3000,
                                color: 'warning',
                                buttons: [{
                                    text: 'Dismiss',
                                    role: 'cancel'
                                }]
                            });
                            await toast.present();
                        } else {
                            const toast = await toastController.create({
                                message: 'An error occurred while identifying the plant. Please try again.',
                                duration: 3000,
                                color: 'danger',
                                buttons: [{
                                    text: 'Dismiss',
                                    role: 'cancel'
                                }]
                            });
                            await toast.present();
                        }
                    }
                },
                error(err) {
                    console.log(err.message);
                },
            });
        }
    },
}