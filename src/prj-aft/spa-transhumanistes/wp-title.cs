fn wp_title x:obj
 if has x "title"
  ret x.title

 if has x "name"
  ret x.name

 stop
end