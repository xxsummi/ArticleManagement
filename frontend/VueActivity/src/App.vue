<template>
  <div id="app">
    <h1>Article Management</h1>
    <ArticleList />
  </div>
</template>

<script>
import ArticleList from './components/ArticleList.vue'

export default {
  name: 'App',
  components: {
    ArticleList,
  },
}
</script>

<style>
body {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background-color: #f5f5f5;
}
</style>
