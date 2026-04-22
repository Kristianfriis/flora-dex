import { reactive } from 'vue'

export const store = reactive({
    languages: [
        { name: "Danish", code: "da-DK" },
        { name: "English", code: "en-US" },
    ],
    currentLanguage: null,
    user: null,
    isAuthenticated: false,
    token: null,
    plantInfo: null
})