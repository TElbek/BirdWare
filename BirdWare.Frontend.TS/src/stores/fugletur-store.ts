import { ref, computed } from 'vue'
import { defineStore } from 'pinia'

export const useFugleturStore = defineStore('fugletur', () => {
    const chosenFugleturId = ref(0);
    const chosenViewMode = ref(0);

    const hasId = computed(() => chosenFugleturId.value != 0);

    function setFugleturId(value: number) {
        chosenFugleturId.value = value;
    }

    function setChosenViewMode(value: number) : void {
        chosenViewMode.value = value;
    }

    return {
        chosenFugleturId,
        chosenViewMode,
        hasId,
        setChosenViewMode,
        setFugleturId
    }
}, {
    persist: true
});