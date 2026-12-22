<template>
    <fugletur-obs-liste></fugletur-obs-liste>
</template>

<script setup lang="ts">
import { onMounted } from 'vue';
import fugleturObsListe from './fugletur-obs-liste.vue';
import { useFugleturStore } from '@/stores/fugletur-store';

const fugleturStore = useFugleturStore();

onMounted(() => {
    fugleturStore.setChosenViewMode(0);
});
</script>