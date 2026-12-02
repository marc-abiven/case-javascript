gn site_download
 assign global.wp_count 0 //init

 let json "res/site.json"

 if not run db_exist
  let site run xhr_get json
  //let site run url_get json

  run db_create
  run db_write site

  ret site
 end

 let created run xhr_get "res/site-created.cson"
 let site run db_read

 if gt created site.created
  let site run xhr_get json
  //let site run url_get json

  run db_write site
 end

 ret site
end
