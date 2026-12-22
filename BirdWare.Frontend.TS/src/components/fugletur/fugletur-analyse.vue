<template>
    <div v-if="state.hasData">
        <tw-grid-cols-generic :itemsPerRow=groupedAnalyse.size :count="groupedAnalyse.size">
            <template v-for="[key, value] in groupedAnalyse" :key="key">
                <fugleturAnalyseType
                    :fugletur="state.fugletur" :analysetype="state.analyseTyper.find((item) => item.analyseType == key)!"
                    :analyseListe="value">
                </fugleturAnalyseType>
            </template>
        </tw-grid-cols-generic>
    </div>
</template>

<script setup lang="ts">
import api from '@/api';
import { reactive, onMounted, computed } from 'vue';
import { type analyseTypeType } from '@/types/analyseTypeType.ts';
import { type fugleturType } from '@/types/fugleturType';
import { useFugleturStore } from '@/stores/fugletur-store';

import fugleturAnalyseType from '@/components/fugletur/fugletur-analyse-type.vue';
import type { analyseType } from '@/types/analyseType';
const fugleturStore = useFugleturStore();

const state = reactive({
    analyseTyper: [] as analyseTypeType[],
    fugletur: {} as fugleturType,
    analyse: [] as analyseType[],
    hasFugletur: false as boolean,
    hasData: false as boolean,
    itemsWithData: 0 as number,
});

onMounted(() => {
    state.itemsWithData = 0;
    getAnalyseTyper();
    getFugletur();
    getAnalyse();
    fugleturStore.setChosenViewMode(1);
});

const groupedAnalyse = computed(() => {
    return Map.groupBy(state.analyse, (item) => item.analyseType);
});

function getAnalyseTyper(): void {
    api.get('analyse/typer').then((response) => {
        state.analyseTyper = response.data;
    });
}

function getFugletur(): void {
    api.get('fugletur/' + fugleturStore.chosenFugleturId).then((response) => {
        state.fugletur = response.data;
        state.hasFugletur = true;
    });
}

function getAnalyse() {
    api.get('fugletur/' + fugleturStore.chosenFugleturId + '/analyse').then((response) => {
        state.analyse = response.data;
        state.hasData = true;
    });
}
</script>