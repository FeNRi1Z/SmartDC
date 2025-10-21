<template>
  <div class="base-input">
    <input
      v-model="inputValue"
      :type="type"
      :placeholder="placeholder"
      @input="$emit('update:modelValue', inputValue)"
    />
  </div>
</template>

<script>
export default {
  name: "BaseInput",
  props: {
    type: {
      type: String,
      default: "text",
    },
    placeholder: {
      type: String,
      default: "",
    },
    modelValue: {
      type: [String, Number],
      default: "",
    },
  },
  emits: ["update:modelValue"],
  data() {
    return {
      inputValue: this.modelValue,
    };
  },
  watch: {
    modelValue(newVal) {
      this.inputValue = newVal;
    },
  },
};
</script>

<style scoped>
.base-input input {
  width: 100%;
  border: none;
  border-bottom: 1px solid #ccc;
  padding: 0.5rem 0;
  font-size: clamp(0.9rem, 0.8rem + 0.2vw, 1rem);
}
.base-input input::placeholder {
  color: grey;
  font-size: clamp(0.8rem, 0.7rem + 0.2vw, 0.9rem);
}
.base-input input:focus {
  outline: none;
  border-bottom-color: var(--primary-color);
}
</style>
