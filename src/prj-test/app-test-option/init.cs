fn init x:etc
 let s "test"
 let o1 obj s
 let o2 obj s o1
 let s obj_option o2
 
 log s
end
