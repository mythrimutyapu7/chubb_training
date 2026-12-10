
//global scope
let compnayName="Tech Solutions";
function displayCompany(){ 
    console.log(compnayName);
}
displayCompany();
console.log(compnayName)


//func scope
function displayEmployee(){
    let employeeName="Mythri"
    console.log(employeeName)
}

displayEmployee()
// console.log(employeeName) //Reference Error


//block scope
if(true){
    let sal=10000;
    const bonus=5000;
    console.log(sal)
    console.log(bonus)
}
// console.log(bonus)