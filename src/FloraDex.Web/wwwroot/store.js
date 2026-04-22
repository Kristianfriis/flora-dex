import { reactive } from 'vue'

export const store = reactive({
    user: null,
    isAuthenticated: false,
    token: null,
    plantInfo: null
})