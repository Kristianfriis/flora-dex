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
          <ion-title>Plant Info</ion-title>
           <ion-buttons slot="end">
          </ion-buttons>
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
            </div>

            <ion-button v-if="update" @click="updatePlantForUser">Update</ion-button>
            <ion-button v-else @click="savePlantToUser">Add</ion-button>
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
            update = true;

            // fetch from /plant/{id} endpoint and set plantInfo
        }

        this.plantInfo = this.store.plantInfo;
    },
    methods: {
        async savePlantToUser() {
            let successToast = await toastController.create({
                message: 'Plant added to your collection!',
                duration: 2000,
                color: 'success',
                buttons: [{
                    text: 'Dismiss',
                    role: 'cancel'
                }]
            });
            successToast.present();
        },
        async updatePlantForUser() {
            let successToast = await toastController.create({
                message: 'Plant updated!',
                duration: 2000,
                color: 'success',
                buttons: [{
                    text: 'Dismiss',
                    role: 'cancel'
                }]
            });
            successToast.present();
        }
    },
}