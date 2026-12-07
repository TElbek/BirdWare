<template>
    <tw-card>
        <tw-card-header :caption="getAnalyseTypeTekst(props.analysetype.analyseType)"
            :count="props.analyseListe.length" :show-count="true"></tw-card-header>
        <tw-flex>
            <art-navn v-for="item in arterSorteret(props.analyseListe)" :art-navn="item.artNavn" :art-id="item.artId"
                :speciel="item.speciel" :su="item.su"></art-navn>
        </tw-flex>
    </tw-card>
</template>

<script setup lang="ts">
import artNavn from '@/components/main/artNavn.vue';
import { type analyseType } from '@/types/analyseType.ts';
import { type analyseTypeType } from '@/types/analyseTypeType.ts';
import { type fugleturType } from '@/types/fugleturType';
import { getNameOfMonth } from '@/ts/dateandtime';

const emit = defineEmits(['dataFound']);

interface fugleturAnalyseProps {
    analyseListe: analyseType[],
    analysetype: analyseTypeType,
    fugletur: fugleturType
}

const props = defineProps<fugleturAnalyseProps>();

function arterSorteret(value: analyseType[]): analyseType[] {
    return value.sort((a, b) => a.artNavn.localeCompare(b.artNavn));
}

function getAnalyseTypeTekst(analyseType: number): string | undefined {
    var analyseTypeTekst = props.analysetype.analyseTypeTekst;

    if (analyseType == 3) {
        return analyseTypeTekst?.replaceAll('[Region]', props.fugletur.regionNavn);
    }
    if (analyseType == 4) {
        return analyseTypeTekst?.replaceAll('[Kommune]', props.fugletur.kommuneNavn + ' Kommune');
    }
    if (analyseType == 5) {
        return analyseTypeTekst?.replaceAll('[Lokalitet]', props.fugletur.lokalitetNavn);
    }
    if (analyseType == 6) {
        return analyseTypeTekst?.replaceAll('[Aar]', props.fugletur.aarstal.toString());
    }
    if (analyseType == 7) {
        return analyseTypeTekst?.replaceAll('[Maaned]', getNameOfMonth(props.fugletur.maaned));
    }

    return analyseTypeTekst;
}
</script>