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
        <div v-if="!store.plantInfo">
          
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
                    <ion-card-title>{{ store.plantInfo.plantName }}</ion-card-title>
                </ion-card-header>

                <ion-card-content>
                    <p>{{ store.plantInfo.description }}</p>
                </ion-card-content>
            </ion-card>

            <ion-card>
                <ion-item lines="none">
                    <ion-icon name="leaf" slot="start" color="success"></ion-icon>
                    <ion-label>Care Instructions</ion-label>
                </ion-item>
                <ion-card-content>
                    {{ store.plantInfo.careInstructions }}
                </ion-card-content>
            </ion-card>
            </div>
</ion-content> 
    </ion-page>
  `,
    setup() { },
    data() {
        return {
            store: store,
        }
    },
    async mounted() {
    },
    methods: {

    },
}